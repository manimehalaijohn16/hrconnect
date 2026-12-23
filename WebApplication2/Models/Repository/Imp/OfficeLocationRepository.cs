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
    public class OfficeLocationRepository : IOfficeLocationRepository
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

        public List<OfficeLocationViewModel> GetAllLocations(string search = null, string locationType = null, string status = null, string letter = null)
        {
            var list = new List<OfficeLocationViewModel>();
            try
            {
                using (var conn = new SqlConnection(GetConnectionString()))
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        var sql = @"SELECT LocationID, LocationType, LocationName, OfficeCode, ClientName,
                                           AddressLine1, AddressLine2, City, State, Country, PostalCode,
                                           Latitude, Longitude, AllowedRadius, AttendanceEnabled, IsActive,
                                           CreatedBy, CreatedDate, UpdatedBy, UpdatedDate
                                    FROM dbo.eng_office_location
                                    WHERE 1=1 ";

                        if (!string.IsNullOrWhiteSpace(locationType) && !locationType.Equals("All", StringComparison.OrdinalIgnoreCase))
                        {
                            sql += " AND LocationType = @LocationType ";
                            cmd.Parameters.AddWithValue("@LocationType", locationType.Trim());
                        }

                        if (!string.IsNullOrWhiteSpace(status) && !status.Equals("All", StringComparison.OrdinalIgnoreCase))
                        {
                            if (status.Equals("Active", StringComparison.OrdinalIgnoreCase))
                            {
                                sql += " AND IsActive = 1 ";
                            }
                            else if (status.Equals("Inactive", StringComparison.OrdinalIgnoreCase))
                            {
                                sql += " AND IsActive = 0 ";
                            }
                        }

                        if (!string.IsNullOrWhiteSpace(letter) && !letter.Equals("All", StringComparison.OrdinalIgnoreCase))
                        {
                            sql += " AND LocationName LIKE @LetterPrefix ";
                            cmd.Parameters.AddWithValue("@LetterPrefix", letter.Trim() + "%");
                        }

                        if (!string.IsNullOrWhiteSpace(search))
                        {
                            sql += @" AND (
                                        LocationName LIKE @SearchPattern 
                                        OR OfficeCode LIKE @SearchPattern 
                                        OR ClientName LIKE @SearchPattern 
                                        OR AddressLine1 LIKE @SearchPattern 
                                        OR AddressLine2 LIKE @SearchPattern 
                                        OR City LIKE @SearchPattern 
                                        OR State LIKE @SearchPattern 
                                        OR Country LIKE @SearchPattern 
                                        OR PostalCode LIKE @SearchPattern
                                    ) ";
                            cmd.Parameters.AddWithValue("@SearchPattern", "%" + search.Trim() + "%");
                        }

                        sql += " ORDER BY LocationName ASC, LocationID DESC ";
                        cmd.CommandText = sql;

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
                logger.Error("Error retrieving office locations", ex);
            }
            return list;
        }

        public OfficeLocationViewModel GetLocationById(int locationId)
        {
            OfficeLocationViewModel location = null;
            try
            {
                using (var conn = new SqlConnection(GetConnectionString()))
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = @"SELECT LocationID, LocationType, LocationName, OfficeCode, ClientName,
                                                   AddressLine1, AddressLine2, City, State, Country, PostalCode,
                                                   Latitude, Longitude, AllowedRadius, AttendanceEnabled, IsActive,
                                                   CreatedBy, CreatedDate, UpdatedBy, UpdatedDate
                                            FROM dbo.eng_office_location
                                            WHERE LocationID = @LocationID";
                        cmd.Parameters.AddWithValue("@LocationID", locationId);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                location = MapFromReader(reader);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                logger.Error($"Error retrieving location {locationId}", ex);
            }
            return location;
        }

        public int CreateLocation(OfficeLocationViewModel location)
        {
            try
            {
                using (var conn = new SqlConnection(GetConnectionString()))
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = @"INSERT INTO dbo.eng_office_location (
                                                LocationType, LocationName, OfficeCode, ClientName,
                                                AddressLine1, AddressLine2, City, State, Country, PostalCode,
                                                Latitude, Longitude, AllowedRadius, AttendanceEnabled, IsActive,
                                                CreatedBy, CreatedDate
                                            ) VALUES (
                                                @LocationType, @LocationName, @OfficeCode, @ClientName,
                                                @AddressLine1, @AddressLine2, @City, @State, @Country, @PostalCode,
                                                @Latitude, @Longitude, @AllowedRadius, @AttendanceEnabled, @IsActive,
                                                @CreatedBy, GETDATE()
                                            );
                                            SELECT SCOPE_IDENTITY();";

                        cmd.Parameters.AddWithValue("@LocationType", location.LocationType ?? "Office");
                        cmd.Parameters.AddWithValue("@LocationName", location.LocationName?.Trim() ?? "");
                        cmd.Parameters.AddWithValue("@OfficeCode", string.IsNullOrWhiteSpace(location.OfficeCode) ? (object)DBNull.Value : location.OfficeCode.Trim());
                        cmd.Parameters.AddWithValue("@ClientName", string.IsNullOrWhiteSpace(location.ClientName) ? (object)DBNull.Value : location.ClientName.Trim());
                        cmd.Parameters.AddWithValue("@AddressLine1", location.AddressLine1?.Trim() ?? "");
                        cmd.Parameters.AddWithValue("@AddressLine2", string.IsNullOrWhiteSpace(location.AddressLine2) ? (object)DBNull.Value : location.AddressLine2.Trim());
                        cmd.Parameters.AddWithValue("@City", location.City?.Trim() ?? "");
                        cmd.Parameters.AddWithValue("@State", location.State?.Trim() ?? "");
                        cmd.Parameters.AddWithValue("@Country", string.IsNullOrWhiteSpace(location.Country) ? "India" : location.Country.Trim());
                        cmd.Parameters.AddWithValue("@PostalCode", location.PostalCode?.Trim() ?? "");
                        cmd.Parameters.AddWithValue("@Latitude", location.Latitude ?? 0m);
                        cmd.Parameters.AddWithValue("@Longitude", location.Longitude ?? 0m);
                        cmd.Parameters.AddWithValue("@AllowedRadius", location.AllowedRadius > 0 ? location.AllowedRadius : 100);
                        cmd.Parameters.AddWithValue("@AttendanceEnabled", location.AttendanceEnabled ? 1 : 0);
                        cmd.Parameters.AddWithValue("@IsActive", location.IsActive);
                        cmd.Parameters.AddWithValue("@CreatedBy", location.CreatedBy.HasValue ? (object)location.CreatedBy.Value : DBNull.Value);

                        var res = cmd.ExecuteScalar();
                        return res != null ? Convert.ToInt32(res) : 0;
                    }
                }
            }
            catch (Exception ex)
            {
                logger.Error("Error creating office location", ex);
                return -1;
            }
        }

        public int UpdateLocation(OfficeLocationViewModel location)
        {
            try
            {
                using (var conn = new SqlConnection(GetConnectionString()))
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = @"UPDATE dbo.eng_office_location SET
                                                LocationType = @LocationType,
                                                LocationName = @LocationName,
                                                OfficeCode = @OfficeCode,
                                                ClientName = @ClientName,
                                                AddressLine1 = @AddressLine1,
                                                AddressLine2 = @AddressLine2,
                                                City = @City,
                                                State = @State,
                                                Country = @Country,
                                                PostalCode = @PostalCode,
                                                Latitude = @Latitude,
                                                Longitude = @Longitude,
                                                AllowedRadius = @AllowedRadius,
                                                AttendanceEnabled = @AttendanceEnabled,
                                                IsActive = @IsActive,
                                                UpdatedBy = @UpdatedBy,
                                                UpdatedDate = GETDATE()
                                            WHERE LocationID = @LocationID";

                        cmd.Parameters.AddWithValue("@LocationID", location.LocationID);
                        cmd.Parameters.AddWithValue("@LocationType", location.LocationType ?? "Office");
                        cmd.Parameters.AddWithValue("@LocationName", location.LocationName?.Trim() ?? "");
                        cmd.Parameters.AddWithValue("@OfficeCode", string.IsNullOrWhiteSpace(location.OfficeCode) ? (object)DBNull.Value : location.OfficeCode.Trim());
                        cmd.Parameters.AddWithValue("@ClientName", string.IsNullOrWhiteSpace(location.ClientName) ? (object)DBNull.Value : location.ClientName.Trim());
                        cmd.Parameters.AddWithValue("@AddressLine1", location.AddressLine1?.Trim() ?? "");
                        cmd.Parameters.AddWithValue("@AddressLine2", string.IsNullOrWhiteSpace(location.AddressLine2) ? (object)DBNull.Value : location.AddressLine2.Trim());
                        cmd.Parameters.AddWithValue("@City", location.City?.Trim() ?? "");
                        cmd.Parameters.AddWithValue("@State", location.State?.Trim() ?? "");
                        cmd.Parameters.AddWithValue("@Country", string.IsNullOrWhiteSpace(location.Country) ? "India" : location.Country.Trim());
                        cmd.Parameters.AddWithValue("@PostalCode", location.PostalCode?.Trim() ?? "");
                        cmd.Parameters.AddWithValue("@Latitude", location.Latitude ?? 0m);
                        cmd.Parameters.AddWithValue("@Longitude", location.Longitude ?? 0m);
                        cmd.Parameters.AddWithValue("@AllowedRadius", location.AllowedRadius > 0 ? location.AllowedRadius : 100);
                        cmd.Parameters.AddWithValue("@AttendanceEnabled", location.AttendanceEnabled ? 1 : 0);
                        cmd.Parameters.AddWithValue("@IsActive", location.IsActive);
                        cmd.Parameters.AddWithValue("@UpdatedBy", location.UpdatedBy.HasValue ? (object)location.UpdatedBy.Value : DBNull.Value);

                        return cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                logger.Error($"Error updating office location {location.LocationID}", ex);
                return -1;
            }
        }

        public int DeleteLocation(int locationId)
        {
            try
            {
                using (var conn = new SqlConnection(GetConnectionString()))
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = @"UPDATE dbo.eng_office_location 
                                            SET IsActive = 0, UpdatedDate = GETDATE() 
                                            WHERE LocationID = @LocationID";
                        cmd.Parameters.AddWithValue("@LocationID", locationId);
                        return cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                logger.Error($"Error deleting office location {locationId}", ex);
                return -1;
            }
        }

        public int ToggleStatus(int locationId, int status)
        {
            try
            {
                using (var conn = new SqlConnection(GetConnectionString()))
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = @"UPDATE dbo.eng_office_location 
                                            SET IsActive = @Status, UpdatedDate = GETDATE() 
                                            WHERE LocationID = @LocationID";
                        cmd.Parameters.AddWithValue("@Status", status);
                        cmd.Parameters.AddWithValue("@LocationID", locationId);
                        return cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                logger.Error($"Error toggling status for location {locationId}", ex);
                return -1;
            }
        }

        public bool IsDuplicate(string locationName, string officeCode, int? excludeId = null)
        {
            try
            {
                using (var conn = new SqlConnection(GetConnectionString()))
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        var sql = @"SELECT TOP 1 LocationID 
                                    FROM dbo.eng_office_location 
                                    WHERE IsActive = 1 AND LocationName = @LocationName ";

                        cmd.Parameters.AddWithValue("@LocationName", locationName?.Trim() ?? "");

                        if (!string.IsNullOrWhiteSpace(officeCode))
                        {
                            sql += " OR (IsActive = 1 AND OfficeCode = @OfficeCode) ";
                            cmd.Parameters.AddWithValue("@OfficeCode", officeCode.Trim());
                        }

                        if (excludeId.HasValue && excludeId.Value > 0)
                        {
                            sql = $"SELECT TOP 1 LocationID FROM ({sql}) AS Sub WHERE Sub.LocationID != @ExcludeID";
                            cmd.Parameters.AddWithValue("@ExcludeID", excludeId.Value);
                        }

                        cmd.CommandText = sql;
                        var result = cmd.ExecuteScalar();
                        return result != null && result != DBNull.Value;
                    }
                }
            }
            catch (Exception ex)
            {
                logger.Error("Error checking duplicate location", ex);
                return false;
            }
        }

        private OfficeLocationViewModel MapFromReader(SqlDataReader reader)
        {
            return new OfficeLocationViewModel
            {
                LocationID = reader["LocationID"] != DBNull.Value ? Convert.ToInt32(reader["LocationID"]) : 0,
                LocationType = reader["LocationType"] != DBNull.Value ? reader["LocationType"].ToString() : "Office",
                LocationName = reader["LocationName"] != DBNull.Value ? reader["LocationName"].ToString() : "",
                OfficeCode = reader["OfficeCode"] != DBNull.Value ? reader["OfficeCode"].ToString() : "",
                ClientName = reader["ClientName"] != DBNull.Value ? reader["ClientName"].ToString() : "",
                AddressLine1 = reader["AddressLine1"] != DBNull.Value ? reader["AddressLine1"].ToString() : "",
                AddressLine2 = reader["AddressLine2"] != DBNull.Value ? reader["AddressLine2"].ToString() : "",
                City = reader["City"] != DBNull.Value ? reader["City"].ToString() : "",
                State = reader["State"] != DBNull.Value ? reader["State"].ToString() : "",
                Country = reader["Country"] != DBNull.Value ? reader["Country"].ToString() : "India",
                PostalCode = reader["PostalCode"] != DBNull.Value ? reader["PostalCode"].ToString() : "",
                Latitude = reader["Latitude"] != DBNull.Value ? Convert.ToDecimal(reader["Latitude"]) : (decimal?)null,
                Longitude = reader["Longitude"] != DBNull.Value ? Convert.ToDecimal(reader["Longitude"]) : (decimal?)null,
                AllowedRadius = reader["AllowedRadius"] != DBNull.Value ? Convert.ToInt32(reader["AllowedRadius"]) : 100,
                AttendanceEnabled = reader["AttendanceEnabled"] != DBNull.Value && Convert.ToInt32(reader["AttendanceEnabled"]) == 1,
                IsActive = reader["IsActive"] != DBNull.Value ? Convert.ToInt32(reader["IsActive"]) : 1,
                CreatedBy = reader["CreatedBy"] != DBNull.Value ? (int?)Convert.ToInt32(reader["CreatedBy"]) : null,
                CreatedDate = reader["CreatedDate"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["CreatedDate"]) : null,
                UpdatedBy = reader["UpdatedBy"] != DBNull.Value ? (int?)Convert.ToInt32(reader["UpdatedBy"]) : null,
                UpdatedDate = reader["UpdatedDate"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["UpdatedDate"]) : null
            };
        }
    }
}
