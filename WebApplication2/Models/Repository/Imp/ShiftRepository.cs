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
    public class ShiftRepository : IShiftRepository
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

        public List<ShiftViewModel> GetAllShifts()
        {
            var list = new List<ShiftViewModel>();
            try
            {
                using (var conn = new SqlConnection(GetConnectionString()))
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = @"SELECT ShiftID, PolicyID, PolicyName, ShiftRequired, LinkedShift, 
                                                   GracePeriodMinutes, MinWorkHours, HalfDayHours, OvertimeStartsAfter,
                                                   GpsRequired, GeofenceRequired, PhotoRequired, AllowWorkFromHome,
                                                   AutoCheckout, NormalCheckIn, NormalCheckOut, IsActive,
                                                   CreatedBy, CreatedDate, UpdatedBy, UpdatedDate
                                            FROM dbo.eng_shift_master 
                                            WHERE IsActive = 1 
                                            ORDER BY ShiftID DESC";

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                list.Add(MapFromReader(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                logger.Error("Error retrieving shifts", ex);
            }
            return list;
        }

        public ShiftViewModel GetShiftById(int shiftId)
        {
            ShiftViewModel shift = null;
            try
            {
                using (var conn = new SqlConnection(GetConnectionString()))
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = @"SELECT ShiftID, PolicyID, PolicyName, ShiftRequired, LinkedShift, 
                                                   GracePeriodMinutes, MinWorkHours, HalfDayHours, OvertimeStartsAfter,
                                                   GpsRequired, GeofenceRequired, PhotoRequired, AllowWorkFromHome,
                                                   AutoCheckout, NormalCheckIn, NormalCheckOut, IsActive,
                                                   CreatedBy, CreatedDate, UpdatedBy, UpdatedDate
                                            FROM dbo.eng_shift_master 
                                            WHERE ShiftID = @ShiftID";
                        cmd.Parameters.AddWithValue("@ShiftID", shiftId);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                shift = MapFromReader(reader);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                logger.Error($"Error retrieving shift {shiftId}", ex);
            }
            return shift;
        }

        public int CreateShift(ShiftViewModel shift)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(shift.PolicyID))
                {
                    shift.PolicyID = GenerateNextPolicyId();
                }

                using (var conn = new SqlConnection(GetConnectionString()))
                {
                    conn.Open();

                    // Prevent duplicate creation if same PolicyID was already submitted
                    if (!string.IsNullOrWhiteSpace(shift.PolicyID))
                    {
                        using (var checkCmd = conn.CreateCommand())
                        {
                            checkCmd.CommandText = "SELECT TOP 1 ShiftID FROM dbo.eng_shift_master WHERE PolicyID = @CheckPolicyID";
                            checkCmd.Parameters.AddWithValue("@CheckPolicyID", shift.PolicyID);
                            var existing = checkCmd.ExecuteScalar();
                            if (existing != null && existing != DBNull.Value)
                            {
                                logger.Warn("Shift with PolicyID {0} already exists. Returning existing ID.", shift.PolicyID);
                                return Convert.ToInt32(existing);
                            }
                        }
                    }

                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = @"INSERT INTO dbo.eng_shift_master (
                                                PolicyID, PolicyName, ShiftRequired, LinkedShift,
                                                GracePeriodMinutes, MinWorkHours, HalfDayHours, OvertimeStartsAfter,
                                                GpsRequired, GeofenceRequired, PhotoRequired, AllowWorkFromHome,
                                                AutoCheckout, NormalCheckIn, NormalCheckOut, IsActive,
                                                CreatedBy, CreatedDate
                                            ) VALUES (
                                                @PolicyID, @PolicyName, @ShiftRequired, @LinkedShift,
                                                @GracePeriodMinutes, @MinWorkHours, @HalfDayHours, @OvertimeStartsAfter,
                                                @GpsRequired, @GeofenceRequired, @PhotoRequired, @AllowWorkFromHome,
                                                @AutoCheckout, @NormalCheckIn, @NormalCheckOut, 1,
                                                @CreatedBy, GETDATE()
                                            );
                                            SELECT SCOPE_IDENTITY();";

                        cmd.Parameters.AddWithValue("@PolicyID", shift.PolicyID ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@PolicyName", shift.PolicyName ?? "");
                        cmd.Parameters.AddWithValue("@ShiftRequired", shift.ShiftRequired ? 1 : 0);
                        cmd.Parameters.AddWithValue("@LinkedShift", shift.LinkedShift ?? "Regular Shift");
                        cmd.Parameters.AddWithValue("@GracePeriodMinutes", shift.GracePeriodMinutes.HasValue ? (object)shift.GracePeriodMinutes.Value : 0);
                        cmd.Parameters.AddWithValue("@MinWorkHours", shift.MinWorkHours ?? "08:00 Hrs");
                        cmd.Parameters.AddWithValue("@HalfDayHours", shift.HalfDayHours ?? "04:00 Hrs");
                        cmd.Parameters.AddWithValue("@OvertimeStartsAfter", shift.OvertimeStartsAfter ?? "09:00 Hrs");
                        cmd.Parameters.AddWithValue("@GpsRequired", shift.GpsRequired ? 1 : 0);
                        cmd.Parameters.AddWithValue("@GeofenceRequired", shift.GeofenceRequired ? 1 : 0);
                        cmd.Parameters.AddWithValue("@PhotoRequired", shift.PhotoRequired ? 1 : 0);
                        cmd.Parameters.AddWithValue("@AllowWorkFromHome", shift.AllowWorkFromHome ? 1 : 0);
                        cmd.Parameters.AddWithValue("@AutoCheckout", shift.AutoCheckout ? 1 : 0);
                        cmd.Parameters.AddWithValue("@NormalCheckIn", shift.NormalCheckIn ?? "09:00 AM");
                        cmd.Parameters.AddWithValue("@NormalCheckOut", shift.NormalCheckOut ?? "06:00 PM");
                        cmd.Parameters.AddWithValue("@CreatedBy", shift.CreatedBy.HasValue ? (object)shift.CreatedBy.Value : DBNull.Value);

                        var res = cmd.ExecuteScalar();
                        return res != null ? Convert.ToInt32(res) : 0;
                    }
                }
            }
            catch (Exception ex)
            {
                logger.Error("Error creating shift", ex);
                return -1;
            }
        }

        public int UpdateShift(ShiftViewModel shift)
        {
            try
            {
                using (var conn = new SqlConnection(GetConnectionString()))
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = @"UPDATE dbo.eng_shift_master SET
                                                PolicyName = @PolicyName,
                                                ShiftRequired = @ShiftRequired,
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
                                            WHERE ShiftID = @ShiftID";

                        cmd.Parameters.AddWithValue("@ShiftID", shift.ShiftID);
                        cmd.Parameters.AddWithValue("@PolicyName", shift.PolicyName ?? "");
                        cmd.Parameters.AddWithValue("@ShiftRequired", shift.ShiftRequired ? 1 : 0);
                        cmd.Parameters.AddWithValue("@LinkedShift", shift.LinkedShift ?? "Regular Shift");
                        cmd.Parameters.AddWithValue("@GracePeriodMinutes", shift.GracePeriodMinutes.HasValue ? (object)shift.GracePeriodMinutes.Value : 0);
                        cmd.Parameters.AddWithValue("@MinWorkHours", shift.MinWorkHours ?? "08:00 Hrs");
                        cmd.Parameters.AddWithValue("@HalfDayHours", shift.HalfDayHours ?? "04:00 Hrs");
                        cmd.Parameters.AddWithValue("@OvertimeStartsAfter", shift.OvertimeStartsAfter ?? "09:00 Hrs");
                        cmd.Parameters.AddWithValue("@GpsRequired", shift.GpsRequired ? 1 : 0);
                        cmd.Parameters.AddWithValue("@GeofenceRequired", shift.GeofenceRequired ? 1 : 0);
                        cmd.Parameters.AddWithValue("@PhotoRequired", shift.PhotoRequired ? 1 : 0);
                        cmd.Parameters.AddWithValue("@AllowWorkFromHome", shift.AllowWorkFromHome ? 1 : 0);
                        cmd.Parameters.AddWithValue("@AutoCheckout", shift.AutoCheckout ? 1 : 0);
                        cmd.Parameters.AddWithValue("@NormalCheckIn", shift.NormalCheckIn ?? "09:00 AM");
                        cmd.Parameters.AddWithValue("@NormalCheckOut", shift.NormalCheckOut ?? "06:00 PM");
                        cmd.Parameters.AddWithValue("@UpdatedBy", shift.UpdatedBy.HasValue ? (object)shift.UpdatedBy.Value : DBNull.Value);

                        return cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                logger.Error($"Error updating shift {shift.ShiftID}", ex);
                return -1;
            }
        }

        public int DeleteShift(int shiftId)
        {
            try
            {
                using (var conn = new SqlConnection(GetConnectionString()))
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = @"UPDATE dbo.eng_shift_master 
                                            SET IsActive = 0, UpdatedDate = GETDATE() 
                                            WHERE ShiftID = @ShiftID";
                        cmd.Parameters.AddWithValue("@ShiftID", shiftId);
                        return cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                logger.Error($"Error deleting shift {shiftId}", ex);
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
                        cmd.CommandText = @"SELECT TOP 1 PolicyID FROM dbo.eng_shift_master ORDER BY ShiftID DESC";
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
            catch
            {
                // Fallback
            }
            return "AR01001";
        }

        private ShiftViewModel MapFromReader(SqlDataReader reader)
        {
            return new ShiftViewModel
            {
                ShiftID = reader["ShiftID"] != DBNull.Value ? Convert.ToInt32(reader["ShiftID"]) : 0,
                PolicyID = reader["PolicyID"] != DBNull.Value ? reader["PolicyID"].ToString() : "",
                PolicyName = reader["PolicyName"] != DBNull.Value ? reader["PolicyName"].ToString() : "",
                ShiftRequired = reader["ShiftRequired"] != DBNull.Value && Convert.ToInt32(reader["ShiftRequired"]) == 1,
                LinkedShift = reader["LinkedShift"] != DBNull.Value ? reader["LinkedShift"].ToString() : "",
                GracePeriodMinutes = reader["GracePeriodMinutes"] != DBNull.Value ? Convert.ToInt32(reader["GracePeriodMinutes"]) : 0,
                MinWorkHours = reader["MinWorkHours"] != DBNull.Value ? reader["MinWorkHours"].ToString() : "",
                HalfDayHours = reader["HalfDayHours"] != DBNull.Value ? reader["HalfDayHours"].ToString() : "",
                OvertimeStartsAfter = reader["OvertimeStartsAfter"] != DBNull.Value ? reader["OvertimeStartsAfter"].ToString() : "",
                GpsRequired = reader["GpsRequired"] != DBNull.Value && Convert.ToInt32(reader["GpsRequired"]) == 1,
                GeofenceRequired = reader["GeofenceRequired"] != DBNull.Value && Convert.ToInt32(reader["GeofenceRequired"]) == 1,
                PhotoRequired = reader["PhotoRequired"] != DBNull.Value && Convert.ToInt32(reader["PhotoRequired"]) == 1,
                AllowWorkFromHome = reader["AllowWorkFromHome"] != DBNull.Value && Convert.ToInt32(reader["AllowWorkFromHome"]) == 1,
                AutoCheckout = reader["AutoCheckout"] != DBNull.Value && Convert.ToInt32(reader["AutoCheckout"]) == 1,
                NormalCheckIn = reader["NormalCheckIn"] != DBNull.Value ? reader["NormalCheckIn"].ToString() : "",
                NormalCheckOut = reader["NormalCheckOut"] != DBNull.Value ? reader["NormalCheckOut"].ToString() : "",
                IsActive = reader["IsActive"] != DBNull.Value ? Convert.ToInt32(reader["IsActive"]) : 1,
                CreatedBy = reader["CreatedBy"] != DBNull.Value ? (int?)Convert.ToInt32(reader["CreatedBy"]) : null,
                CreatedDate = reader["CreatedDate"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["CreatedDate"]) : null,
                UpdatedBy = reader["UpdatedBy"] != DBNull.Value ? (int?)Convert.ToInt32(reader["UpdatedBy"]) : null,
                UpdatedDate = reader["UpdatedDate"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["UpdatedDate"]) : null
            };
        }
    }
}
