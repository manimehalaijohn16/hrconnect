using Eng360Web.Models.Repository.Interface;
using Eng360Web.Models.ViewModel;
using NLog;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace Eng360Web.Models.Repository.Imp
{
    public class AttendanceRulesRepository : IAttendanceRulesRepository
    {
        private readonly Logger logger = LogManager.GetCurrentClassLogger();

        private string GetConnectionString()
        {
            if (ConfigurationManager.ConnectionStrings["ErrorConnection"] != null)
                return ConfigurationManager.ConnectionStrings["ErrorConnection"].ConnectionString;

            if (ConfigurationManager.ConnectionStrings["HangfireConnection"] != null)
                return ConfigurationManager.ConnectionStrings["HangfireConnection"].ConnectionString;

            var efConn = ConfigurationManager.ConnectionStrings["Eng360DemoEntities"].ConnectionString;
            var builder = new System.Data.Entity.Core.EntityClient.EntityConnectionStringBuilder(efConn);
            return builder.ProviderConnectionString;
        }

        public AttendanceRulesViewModel GetActivePolicy()
        {
            AttendanceRulesViewModel policy = null;
            try
            {
                using (var conn = new SqlConnection(GetConnectionString()))
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = @"SELECT TOP 1 RuleID, PolicyID, PolicyName, ShiftRequired, LinkedShiftID, LinkedShift,
                                                   GracePeriodMinutes, MinWorkHours, HalfDayHours, OvertimeStartsAfter,
                                                   GpsRequired, GeofenceRequired, PhotoRequired, AllowWorkFromHome,
                                                   AutoCheckout, NormalCheckIn, NormalCheckOut, IsActive,
                                                   CreatedBy, CreatedDate, UpdatedBy, UpdatedDate
                                            FROM dbo.eng_attendance_rules
                                            WHERE IsActive = 1
                                            ORDER BY RuleID DESC";

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                policy = MapFromReader(reader);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                logger.Error("Error retrieving active attendance policy", ex);
            }
            return policy;
        }

        public AttendanceRulesViewModel GetPolicyById(int ruleId)
        {
            AttendanceRulesViewModel policy = null;
            try
            {
                using (var conn = new SqlConnection(GetConnectionString()))
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = @"SELECT RuleID, PolicyID, PolicyName, ShiftRequired, LinkedShiftID, LinkedShift,
                                                   GracePeriodMinutes, MinWorkHours, HalfDayHours, OvertimeStartsAfter,
                                                   GpsRequired, GeofenceRequired, PhotoRequired, AllowWorkFromHome,
                                                   AutoCheckout, NormalCheckIn, NormalCheckOut, IsActive,
                                                   CreatedBy, CreatedDate, UpdatedBy, UpdatedDate
                                            FROM dbo.eng_attendance_rules
                                            WHERE RuleID = @RuleID";
                        cmd.Parameters.AddWithValue("@RuleID", ruleId);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                policy = MapFromReader(reader);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                logger.Error($"Error retrieving attendance policy by id {ruleId}", ex);
            }
            return policy;
        }

        public int CreatePolicy(AttendanceRulesViewModel policy)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(policy.PolicyID))
                {
                    policy.PolicyID = GenerateNextPolicyId();
                }

                using (var conn = new SqlConnection(GetConnectionString()))
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = @"INSERT INTO dbo.eng_attendance_rules (
                                                PolicyID, PolicyName, ShiftRequired, LinkedShiftID, LinkedShift,
                                                GracePeriodMinutes, MinWorkHours, HalfDayHours, OvertimeStartsAfter,
                                                GpsRequired, GeofenceRequired, PhotoRequired, AllowWorkFromHome,
                                                AutoCheckout, NormalCheckIn, NormalCheckOut, IsActive,
                                                CreatedBy, CreatedDate
                                            ) VALUES (
                                                @PolicyID, @PolicyName, @ShiftRequired, @LinkedShiftID, @LinkedShift,
                                                @GracePeriodMinutes, @MinWorkHours, @HalfDayHours, @OvertimeStartsAfter,
                                                @GpsRequired, @GeofenceRequired, @PhotoRequired, @AllowWorkFromHome,
                                                @AutoCheckout, @NormalCheckIn, @NormalCheckOut, 1,
                                                @CreatedBy, GETDATE()
                                            );
                                            SELECT SCOPE_IDENTITY();";

                        cmd.Parameters.AddWithValue("@PolicyID", policy.PolicyID ?? "AR01002");
                        cmd.Parameters.AddWithValue("@PolicyName", policy.PolicyName ?? "Standard Attendance Policy");
                        cmd.Parameters.AddWithValue("@ShiftRequired", policy.ShiftRequired ? 1 : 0);
                        cmd.Parameters.AddWithValue("@LinkedShiftID", policy.LinkedShiftID.HasValue ? (object)policy.LinkedShiftID.Value : DBNull.Value);
                        cmd.Parameters.AddWithValue("@LinkedShift", (object)policy.LinkedShift ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@GracePeriodMinutes", policy.GracePeriodMinutes.HasValue ? policy.GracePeriodMinutes.Value : 15);
                        cmd.Parameters.AddWithValue("@MinWorkHours", policy.MinWorkHours ?? "08:00 Hrs");
                        cmd.Parameters.AddWithValue("@HalfDayHours", policy.HalfDayHours ?? "04:00 Hrs");
                        cmd.Parameters.AddWithValue("@OvertimeStartsAfter", policy.OvertimeStartsAfter ?? "09:00 Hrs");
                        cmd.Parameters.AddWithValue("@GpsRequired", policy.GpsRequired ? 1 : 0);
                        cmd.Parameters.AddWithValue("@GeofenceRequired", policy.GeofenceRequired ? 1 : 0);
                        cmd.Parameters.AddWithValue("@PhotoRequired", policy.PhotoRequired ? 1 : 0);
                        cmd.Parameters.AddWithValue("@AllowWorkFromHome", policy.AllowWorkFromHome ? 1 : 0);
                        cmd.Parameters.AddWithValue("@AutoCheckout", policy.AutoCheckout ? 1 : 0);
                        cmd.Parameters.AddWithValue("@NormalCheckIn", policy.NormalCheckIn ?? "09:00 AM");
                        cmd.Parameters.AddWithValue("@NormalCheckOut", policy.NormalCheckOut ?? "06:00 PM");
                        cmd.Parameters.AddWithValue("@CreatedBy", policy.CreatedBy.HasValue ? (object)policy.CreatedBy.Value : DBNull.Value);

                        var res = cmd.ExecuteScalar();
                        return res != null ? Convert.ToInt32(res) : 0;
                    }
                }
            }
            catch (Exception ex)
            {
                logger.Error("Error creating attendance policy", ex);
                return -1;
            }
        }

        public int UpdatePolicy(AttendanceRulesViewModel policy)
        {
            try
            {
                using (var conn = new SqlConnection(GetConnectionString()))
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = @"UPDATE dbo.eng_attendance_rules SET
                                                PolicyName = @PolicyName,
                                                ShiftRequired = @ShiftRequired,
                                                LinkedShiftID = @LinkedShiftID,
                                                LinkedShift = @LinkedShift,
                                                GracePeriodMinutes = @GracePeriodMinutes,
                                                MinWorkHours = @MinWorkHours,
                                                HalfDayHours = @HalfDayHours,
                                                OvertimeStartsAfter = @OvertimeStartsAfter,
                                                GpsRequired = @GpsRequired,
                                                GeofenceRequired = @GeofenceRequired,
                                                PhotoRequired = @PhotoRequired,
                                                AllowWorkFromHome = @AllowWorkFromHome,
                                                AutoCheckout = @AutoCheckout,
                                                NormalCheckIn = @NormalCheckIn,
                                                NormalCheckOut = @NormalCheckOut,
                                                UpdatedBy = @UpdatedBy,
                                                UpdatedDate = GETDATE()
                                            WHERE RuleID = @RuleID";

                        cmd.Parameters.AddWithValue("@RuleID", policy.RuleID);
                        cmd.Parameters.AddWithValue("@PolicyName", policy.PolicyName ?? "Standard Attendance Policy");
                        cmd.Parameters.AddWithValue("@ShiftRequired", policy.ShiftRequired ? 1 : 0);
                        cmd.Parameters.AddWithValue("@LinkedShiftID", policy.LinkedShiftID.HasValue ? (object)policy.LinkedShiftID.Value : DBNull.Value);
                        cmd.Parameters.AddWithValue("@LinkedShift", (object)policy.LinkedShift ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@GracePeriodMinutes", policy.GracePeriodMinutes.HasValue ? policy.GracePeriodMinutes.Value : 15);
                        cmd.Parameters.AddWithValue("@MinWorkHours", policy.MinWorkHours ?? "08:00 Hrs");
                        cmd.Parameters.AddWithValue("@HalfDayHours", policy.HalfDayHours ?? "04:00 Hrs");
                        cmd.Parameters.AddWithValue("@OvertimeStartsAfter", policy.OvertimeStartsAfter ?? "09:00 Hrs");
                        cmd.Parameters.AddWithValue("@GpsRequired", policy.GpsRequired ? 1 : 0);
                        cmd.Parameters.AddWithValue("@GeofenceRequired", policy.GeofenceRequired ? 1 : 0);
                        cmd.Parameters.AddWithValue("@PhotoRequired", policy.PhotoRequired ? 1 : 0);
                        cmd.Parameters.AddWithValue("@AllowWorkFromHome", policy.AllowWorkFromHome ? 1 : 0);
                        cmd.Parameters.AddWithValue("@AutoCheckout", policy.AutoCheckout ? 1 : 0);
                        cmd.Parameters.AddWithValue("@NormalCheckIn", policy.NormalCheckIn ?? "09:00 AM");
                        cmd.Parameters.AddWithValue("@NormalCheckOut", policy.NormalCheckOut ?? "06:00 PM");
                        cmd.Parameters.AddWithValue("@UpdatedBy", policy.UpdatedBy.HasValue ? (object)policy.UpdatedBy.Value : DBNull.Value);

                        return cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                logger.Error($"Error updating attendance policy {policy.RuleID}", ex);
                return -1;
            }
        }

        public string GenerateNextPolicyId()
        {
            try
            {
                using (var conn = new SqlConnection(GetConnectionString()))
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = @"SELECT TOP 1 PolicyID FROM dbo.eng_attendance_rules ORDER BY RuleID DESC";
                        var lastIdObj = cmd.ExecuteScalar();
                        if (lastIdObj != null && lastIdObj != DBNull.Value)
                        {
                            string lastId = lastIdObj.ToString();
                            int num;
                            if (lastId.StartsWith("AR") && int.TryParse(lastId.Substring(2), out num))
                            {
                                return $"AR{(num + 1):D5}";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                logger.Warn("Could not query last policy id from eng_attendance_rules: {0}", ex.Message);
            }
            return "AR01002";
        }

        public List<ShiftViewModel> GetAvailableShifts()
        {
            var list = new List<ShiftViewModel>();
            try
            {
                using (var conn = new SqlConnection(GetConnectionString()))
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = @"SELECT ShiftID, PolicyID, PolicyName, LinkedShift, NormalCheckIn, NormalCheckOut, MinWorkHours, IsActive
                                            FROM dbo.eng_shift_master
                                            WHERE IsActive = 1
                                            ORDER BY ShiftID ASC";

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                list.Add(new ShiftViewModel
                                {
                                    ShiftID = Convert.ToInt32(reader["ShiftID"]),
                                    PolicyID = reader["PolicyID"] != DBNull.Value ? reader["PolicyID"].ToString() : "",
                                    PolicyName = reader["PolicyName"] != DBNull.Value ? reader["PolicyName"].ToString() : "",
                                    LinkedShift = reader["LinkedShift"] != DBNull.Value ? reader["LinkedShift"].ToString() : "",
                                    NormalCheckIn = reader["NormalCheckIn"] != DBNull.Value ? reader["NormalCheckIn"].ToString() : "",
                                    NormalCheckOut = reader["NormalCheckOut"] != DBNull.Value ? reader["NormalCheckOut"].ToString() : "",
                                    MinWorkHours = reader["MinWorkHours"] != DBNull.Value ? reader["MinWorkHours"].ToString() : "",
                                    IsActive = Convert.ToInt32(reader["IsActive"])
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                logger.Error("Error retrieving available shifts for attendance rules", ex);
            }
            return list;
        }

        private AttendanceRulesViewModel MapFromReader(SqlDataReader reader)
        {
            return new AttendanceRulesViewModel
            {
                RuleID = Convert.ToInt32(reader["RuleID"]),
                PolicyID = reader["PolicyID"] != DBNull.Value ? reader["PolicyID"].ToString() : "AR01002",
                PolicyName = reader["PolicyName"] != DBNull.Value ? reader["PolicyName"].ToString() : "Standard Attendance Policy",
                ShiftRequired = reader["ShiftRequired"] != DBNull.Value && (Convert.ToInt32(reader["ShiftRequired"]) == 1 || Convert.ToBoolean(reader["ShiftRequired"])),
                LinkedShiftID = reader["LinkedShiftID"] != DBNull.Value ? (int?)Convert.ToInt32(reader["LinkedShiftID"]) : null,
                LinkedShift = reader["LinkedShift"] != DBNull.Value ? reader["LinkedShift"].ToString() : "",
                GracePeriodMinutes = reader["GracePeriodMinutes"] != DBNull.Value ? (int?)Convert.ToInt32(reader["GracePeriodMinutes"]) : 15,
                MinWorkHours = reader["MinWorkHours"] != DBNull.Value ? reader["MinWorkHours"].ToString() : "08:00 Hrs",
                HalfDayHours = reader["HalfDayHours"] != DBNull.Value ? reader["HalfDayHours"].ToString() : "04:00 Hrs",
                OvertimeStartsAfter = reader["OvertimeStartsAfter"] != DBNull.Value ? reader["OvertimeStartsAfter"].ToString() : "09:00 Hrs",
                GpsRequired = reader["GpsRequired"] != DBNull.Value && (Convert.ToInt32(reader["GpsRequired"]) == 1 || Convert.ToBoolean(reader["GpsRequired"])),
                GeofenceRequired = reader["GeofenceRequired"] != DBNull.Value && (Convert.ToInt32(reader["GeofenceRequired"]) == 1 || Convert.ToBoolean(reader["GeofenceRequired"])),
                PhotoRequired = reader["PhotoRequired"] != DBNull.Value && (Convert.ToInt32(reader["PhotoRequired"]) == 1 || Convert.ToBoolean(reader["PhotoRequired"])),
                AllowWorkFromHome = reader["AllowWorkFromHome"] != DBNull.Value && (Convert.ToInt32(reader["AllowWorkFromHome"]) == 1 || Convert.ToBoolean(reader["AllowWorkFromHome"])),
                AutoCheckout = reader["AutoCheckout"] != DBNull.Value && (Convert.ToInt32(reader["AutoCheckout"]) == 1 || Convert.ToBoolean(reader["AutoCheckout"])),
                NormalCheckIn = reader["NormalCheckIn"] != DBNull.Value ? reader["NormalCheckIn"].ToString() : "09:00 AM",
                NormalCheckOut = reader["NormalCheckOut"] != DBNull.Value ? reader["NormalCheckOut"].ToString() : "06:00 PM",
                IsActive = Convert.ToInt32(reader["IsActive"]),
                CreatedBy = reader["CreatedBy"] != DBNull.Value ? (int?)Convert.ToInt32(reader["CreatedBy"]) : null,
                CreatedDate = reader["CreatedDate"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["CreatedDate"]) : null,
                UpdatedBy = reader["UpdatedBy"] != DBNull.Value ? (int?)Convert.ToInt32(reader["UpdatedBy"]) : null,
                UpdatedDate = reader["UpdatedDate"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["UpdatedDate"]) : null
            };
        }
    }
}
