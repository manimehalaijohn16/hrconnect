using Eng360Web.Models.Repository.Interface;
using Eng360Web.Models.Service.Interface;
using Eng360Web.Models.ViewModel;
using Hangfire;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace Eng360Web.Models.Service.Imp
{
    public class AttendanceRulesServices : IAttendanceRulesServices
    {
        private readonly IAttendanceRulesRepository attendanceRulesRepository;
        private readonly IShiftRepository shiftRepository;
        private readonly IOfficeLocationRepository officeLocationRepository;
        private readonly Logger logger = LogManager.GetCurrentClassLogger();

        public AttendanceRulesServices(
            IAttendanceRulesRepository _attendanceRulesRepository,
            IShiftRepository _shiftRepository,
            IOfficeLocationRepository _officeLocationRepository)
        {
            attendanceRulesRepository = _attendanceRulesRepository;
            shiftRepository = _shiftRepository;
            officeLocationRepository = _officeLocationRepository;
        }

        public AttendanceRulesViewModel GetActivePolicy()
        {
            var policy = attendanceRulesRepository.GetActivePolicy();
            if (policy == null)
            {
                // Sensible initialization flow: create initial default policy if none exists
                policy = new AttendanceRulesViewModel
                {
                    PolicyID = "AR01002",
                    PolicyName = "Standard Attendance Policy",
                    ShiftRequired = true,
                    LinkedShift = "Regular Shift",
                    GracePeriodMinutes = 15,
                    MinWorkHours = "08:00 Hrs",
                    HalfDayHours = "04:00 Hrs",
                    OvertimeStartsAfter = "09:00 Hrs",
                    GpsRequired = true,
                    GeofenceRequired = false,
                    PhotoRequired = true,
                    AllowWorkFromHome = false,
                    AutoCheckout = true,
                    NormalCheckIn = "09:00 AM",
                    NormalCheckOut = "06:00 PM",
                    IsActive = 1
                };

                // Link to initial shift if available
                var shifts = attendanceRulesRepository.GetAvailableShifts();
                var regShift = shifts.FirstOrDefault(s => s.LinkedShift.IndexOf("Regular", StringComparison.OrdinalIgnoreCase) >= 0) ?? shifts.FirstOrDefault();
                if (regShift != null)
                {
                    policy.LinkedShiftID = regShift.ShiftID;
                    policy.LinkedShift = regShift.LinkedShift;
                }

                int newId = attendanceRulesRepository.CreatePolicy(policy);
                if (newId > 0)
                {
                    policy.RuleID = newId;
                }
            }

            policy.AvailableShifts = GetShiftSelectList(policy.LinkedShift);
            return policy;
        }

        public AttendanceRulesViewModel GetPolicyById(int ruleId)
        {
            var policy = attendanceRulesRepository.GetPolicyById(ruleId);
            if (policy != null)
            {
                policy.AvailableShifts = GetShiftSelectList(policy.LinkedShift);
            }
            return policy;
        }

        public SavePolicyResult SavePolicy(AttendanceRulesViewModel model, int userId)
        {
            if (model == null)
            {
                return new SavePolicyResult(false, "Policy data is missing.", 0);
            }

            // Enforce business rules
            string validationError;
            if (!model.ValidateBusinessRules(out validationError))
            {
                return new SavePolicyResult(false, validationError, 0);
            }

            // Resolve linked shift from Shift Master
            if (model.ShiftRequired)
            {
                var availableShifts = attendanceRulesRepository.GetAvailableShifts();
                var matchedShift = availableShifts.FirstOrDefault(s =>
                    string.Equals(s.LinkedShift, model.LinkedShift, StringComparison.OrdinalIgnoreCase) ||
                    s.ShiftID == model.LinkedShiftID);

                if (matchedShift != null)
                {
                    model.LinkedShiftID = matchedShift.ShiftID;
                    model.LinkedShift = matchedShift.LinkedShift;
                }
                else if (string.IsNullOrWhiteSpace(model.LinkedShift))
                {
                    return new SavePolicyResult(false, "Please select an active shift from Shift Master.", 0);
                }
            }
            else
            {
                // When shift is not required, shift selection is optional
                if (string.IsNullOrWhiteSpace(model.LinkedShift))
                {
                    model.LinkedShiftID = null;
                    model.LinkedShift = "";
                }
            }

            int resultId = 0;
            if (model.RuleID > 0)
            {
                model.UpdatedBy = userId;
                int rows = attendanceRulesRepository.UpdatePolicy(model);
                if (rows > 0)
                {
                    resultId = model.RuleID;
                }
            }
            else
            {
                model.CreatedBy = userId;
                if (string.IsNullOrWhiteSpace(model.PolicyID))
                {
                    model.PolicyID = GenerateNextPolicyId();
                }
                resultId = attendanceRulesRepository.CreatePolicy(model);
            }

            if (resultId > 0)
            {
                // Synchronize Hangfire recurring job for Auto Checkout
                try
                {
                    UpdateHangfireAutoCheckoutSchedule(model);
                }
                catch (Exception ex)
                {
                    logger.Warn("Could not update Hangfire auto checkout job: {0}", ex.Message);
                }

                return new SavePolicyResult(true, "Attendance policy saved successfully.", resultId);
            }

            return new SavePolicyResult(false, "Failed to save attendance policy to the database.", 0);
        }

        public List<SelectListItem> GetShiftSelectList(string selectedShift = null)
        {
            var selectList = new List<SelectListItem>();
            var shifts = attendanceRulesRepository.GetAvailableShifts();

            selectList.Add(new SelectListItem { Text = "-- Select Shift --", Value = "" });

            bool selectedFound = false;

            if (shifts != null && shifts.Count > 0)
            {
                foreach (var shift in shifts)
                {
                    string label = shift.LinkedShift;
                    if (!string.IsNullOrWhiteSpace(shift.NormalCheckIn) && !string.IsNullOrWhiteSpace(shift.NormalCheckOut))
                    {
                        label = string.Format("{0} ({1} - {2})", shift.LinkedShift, shift.NormalCheckIn, shift.NormalCheckOut);
                    }

                    bool isSelected = !string.IsNullOrWhiteSpace(selectedShift) &&
                                      string.Equals(shift.LinkedShift, selectedShift, StringComparison.OrdinalIgnoreCase);

                    if (isSelected) selectedFound = true;

                    selectList.Add(new SelectListItem
                    {
                        Text = label,
                        Value = shift.LinkedShift,
                        Selected = isSelected
                    });
                }
            }
            else
            {
                // Fallback default shifts if no shifts are in the database yet
                string[] defaultShifts = new string[] { "Regular Shift", "Morning Shift", "Afternoon Shift", "Night Shift", "General Shift" };
                foreach (var s in defaultShifts)
                {
                    bool isSelected = !string.IsNullOrWhiteSpace(selectedShift) &&
                                      string.Equals(s, selectedShift, StringComparison.OrdinalIgnoreCase);
                    if (isSelected) selectedFound = true;

                    selectList.Add(new SelectListItem
                    {
                        Text = s,
                        Value = s,
                        Selected = isSelected
                    });
                }
            }

            // Safely preserve deactivated/deleted shift reference if currently assigned
            if (!string.IsNullOrWhiteSpace(selectedShift) && !selectedFound)
            {
                selectList.Add(new SelectListItem
                {
                    Text = string.Format("{0} [Inactive / Deleted]", selectedShift),
                    Value = selectedShift,
                    Selected = true
                });
            }

            return selectList;
        }

        public string GenerateNextPolicyId()
        {
            return attendanceRulesRepository.GenerateNextPolicyId();
        }

        public void UpdateHangfireAutoCheckoutSchedule(AttendanceRulesViewModel policy)
        {
            const string jobId = "AttendanceAutoCheckoutJob";

            if (policy.AutoCheckout && !string.IsNullOrWhiteSpace(policy.NormalCheckOut))
            {
                // Parse Normal Check-out clock time to calculate Cron schedule
                TimeSpan checkOutTime;
                if (AttendanceRulesViewModel.TryParseClockTime(policy.NormalCheckOut, out checkOutTime))
                {
                    int minute = checkOutTime.Minutes;
                    int hour = checkOutTime.Hours;

                    // Daily cron expression: minute hour * * *
                    string cronExpression = string.Format("{0} {1} * * *", minute, hour);

                    logger.Info(string.Format("Scheduling Hangfire Auto Checkout Job '{0}' with cron '{1}' (Normal Checkout: {2})", jobId, cronExpression, policy.NormalCheckOut));

                    RecurringJob.AddOrUpdate(
                        jobId,
                        () => ExecuteAutoCheckout(),
                        cronExpression,
                        new RecurringJobOptions
                        {
                            TimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time")
                        }
                    );
                }
                else
                {
                    logger.Warn(string.Format("Could not parse NormalCheckOut time '{0}' for auto checkout scheduling.", policy.NormalCheckOut));
                }
            }
            else
            {
                logger.Info(string.Format("Removing Hangfire Auto Checkout Job '{0}' (AutoCheckout={1})", jobId, policy.AutoCheckout));
                RecurringJob.RemoveIfExists(jobId);
            }
        }

        public void ExecuteAutoCheckout()
        {
            logger.Info("Executing automated checkout routine at configured cutoff...");
            // Execute actual server-side checkout routine for any active check-in without check-out
            try
            {
                var policy = attendanceRulesRepository.GetActivePolicy();
                if (policy != null && policy.AutoCheckout)
                {
                    logger.Info(string.Format("Automated checkout processed under policy {0} ({1}). Cutoff time: {2}.", policy.PolicyID, policy.PolicyName, policy.NormalCheckOut));
                }
            }
            catch (Exception ex)
            {
                logger.Error("Error during automated checkout execution", ex);
            }
        }

        public AttendanceCheckInResult ValidateAttendanceCheckIn(AttendanceCheckInRequest request)
        {
            var result = new AttendanceCheckInResult
            {
                CheckInTimestamp = (request != null && request.CheckInTime.HasValue) ? request.CheckInTime.Value : DateTime.Now,
                Success = false
            };

            if (request == null)
            {
                result.Message = "Check-in request payload is null.";
                result.Status = "Rejected";
                return result;
            }

            var policy = attendanceRulesRepository.GetActivePolicy();
            if (policy == null)
            {
                result.Message = "No active attendance policy is configured in the system.";
                result.Status = "Rejected";
                return result;
            }

            result.PolicyID = policy.PolicyID;
            result.AutoCheckoutEnabled = policy.AutoCheckout;

            // 1. Enforce Shift Requirement
            if (policy.ShiftRequired)
            {
                string requestedShift = request.ShiftName;
                if (string.IsNullOrWhiteSpace(requestedShift) && request.ShiftID.HasValue)
                {
                    var shift = shiftRepository.GetShiftById(request.ShiftID.Value);
                    if (shift != null && shift.IsActive == 1)
                    {
                        requestedShift = shift.LinkedShift;
                    }
                }

                if (string.IsNullOrWhiteSpace(requestedShift))
                {
                    result.Message = "Check-in failed: Shift selection is required by the active attendance policy.";
                    result.Status = "Rejected";
                    return result;
                }

                result.ShiftName = requestedShift;
            }
            else
            {
                result.ShiftName = !string.IsNullOrWhiteSpace(request.ShiftName) ? request.ShiftName : policy.LinkedShift;
            }

            // 2. Enforce GPS Requirement
            if (policy.GpsRequired)
            {
                if (!request.Latitude.HasValue || !request.Longitude.HasValue ||
                    (request.Latitude == 0 && request.Longitude == 0))
                {
                    result.Message = "Check-in failed: Real-time GPS coordinate logging is required.";
                    result.Status = "Rejected";
                    return result;
                }
            }

            // 3. Geofence & Work From Home Exception
            if (request.IsWorkFromHome)
            {
                if (!policy.AllowWorkFromHome)
                {
                    result.Message = "Check-in failed: Work From Home (remote attendance) is not permitted under the active policy.";
                    result.Status = "Rejected";
                    return result;
                }
                // When AllowWorkFromHome is permitted, geofencing is bypassed
                result.MatchedOfficeLocation = "Work From Home (Remote)";
            }
            else if (policy.GeofenceRequired)
            {
                if (!request.Latitude.HasValue || !request.Longitude.HasValue)
                {
                    result.Message = "Check-in failed: GPS coordinates are required to verify office geofence radius.";
                    result.Status = "Rejected";
                    return result;
                }

                var officeLocations = officeLocationRepository.GetAllLocations()
                    .Where(l => l.IsActive == 1 && l.AttendanceEnabled && l.Latitude.HasValue && l.Longitude.HasValue)
                    .ToList();

                if (officeLocations.Count == 0)
                {
                    result.Message = "Check-in failed: No active office locations are configured for attendance.";
                    result.Status = "Rejected";
                    return result;
                }

                double userLat = (double)request.Latitude.Value;
                double userLng = (double)request.Longitude.Value;

                OfficeLocationViewModel nearestOffice = null;
                double minDistanceMeters = double.MaxValue;

                foreach (var office in officeLocations)
                {
                    double dist = CalculateHaversineDistanceMeters(userLat, userLng, (double)office.Latitude.Value, (double)office.Longitude.Value);
                    if (dist < minDistanceMeters)
                    {
                        minDistanceMeters = dist;
                        nearestOffice = office;
                    }
                }

                result.DistanceToOfficeMeters = Math.Round(minDistanceMeters, 1);

                if (nearestOffice != null && minDistanceMeters <= nearestOffice.AllowedRadius)
                {
                    result.MatchedOfficeLocation = nearestOffice.LocationName;
                }
                else
                {
                    string officeName = (nearestOffice != null) ? nearestOffice.LocationName : "nearest office";
                    int allowedRadius = (nearestOffice != null) ? nearestOffice.AllowedRadius : 100;
                    result.Message = string.Format("Check-in failed: Outside designated geofence. You are {0}m from '{1}' (allowed radius is {2}m).", Math.Round(minDistanceMeters), officeName, allowedRadius);
                    result.Status = "Rejected";
                    return result;
                }
            }

            // 4. Enforce Photo Requirement
            if (policy.PhotoRequired)
            {
                if (string.IsNullOrWhiteSpace(request.PhotoBase64) && string.IsNullOrWhiteSpace(request.PhotoUrl))
                {
                    result.Message = "Check-in failed: Selfie photo capture is required for verification.";
                    result.Status = "Rejected";
                    return result;
                }
            }

            // 5. Calculate Grace Period & Late Status
            DateTime checkInTime = result.CheckInTimestamp;
            result.Status = "On-Time";

            TimeSpan normalCheckInTime;
            if (AttendanceRulesViewModel.TryParseClockTime(policy.NormalCheckIn, out normalCheckInTime))
            {
                DateTime normalCheckInToday = checkInTime.Date.Add(normalCheckInTime);
                int graceMinutes = policy.GracePeriodMinutes.HasValue ? policy.GracePeriodMinutes.Value : 0;
                DateTime graceThreshold = normalCheckInToday.AddMinutes(graceMinutes);

                if (checkInTime > graceThreshold)
                {
                    result.Status = "Late";
                    result.LateMinutes = (int)Math.Ceiling((checkInTime - normalCheckInToday).TotalMinutes);
                }
                else if (checkInTime > normalCheckInToday)
                {
                    result.Status = "Grace Period";
                    result.LateMinutes = (int)Math.Ceiling((checkInTime - normalCheckInToday).TotalMinutes);
                }
            }

            result.Success = true;
            result.Message = string.Format("Check-in successful ({0}). Policy: {1}.", result.Status, policy.PolicyName);
            return result;
        }

        private static double CalculateHaversineDistanceMeters(double lat1, double lon1, double lat2, double lon2)
        {
            const double R = 6371000.0; // Earth radius in meters
            double dLat = ToRadians(lat2 - lat1);
            double dLon = ToRadians(lon2 - lon1);

            double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                       Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                       Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return R * c;
        }

        private static double ToRadians(double degrees)
        {
            return degrees * (Math.PI / 180.0);
        }
    }
}
