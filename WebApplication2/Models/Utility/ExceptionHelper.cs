using NLog;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity.Validation;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;

namespace Eng360Web.Models.Utility
{
    public class ExceptionHelper
    {
        public static void LogExceptionToDB(string ClassName, string Method, Exception Ex)
        {
            try
            {
                using (SqlConnection objConn = new SqlConnection(ConfigurationManager.ConnectionStrings["ErrorConnection"].ConnectionString))
                {
                    objConn.Open();

                    StringBuilder sbErrorMessage = new StringBuilder();
                    sbErrorMessage.AppendLine(Ex.Message);

                    if (Ex.GetType().ToString() == "System.Data.Entity.Validation.DbEntityValidationException")
                    {
                        DbEntityValidationException dbEx = Ex as DbEntityValidationException;
                        if (dbEx != null)
                        {
                            if (dbEx.EntityValidationErrors.Count() > 0)
                            {
                                foreach (var err in dbEx.EntityValidationErrors)
                                {
                                    foreach (var deError in err.ValidationErrors)
                                    {
                                        sbErrorMessage.AppendLine($"Entity Error: {deError.ErrorMessage}");
                                        sbErrorMessage.AppendLine($"Entity Property: {deError.PropertyName}");
                                    }
                                }
                            }
                        }
                    }

                    SqlCommand sqlCmd = new SqlCommand();
                    sqlCmd.Connection = objConn;
                    sqlCmd.CommandType = System.Data.CommandType.StoredProcedure;
                    sqlCmd.CommandText = "dbo.pr_LogException";
                    sqlCmd.Parameters.AddWithValue("@ExceptionClass", ClassName);
                    sqlCmd.Parameters.AddWithValue("@ExceptionMethod", Method);
                    sqlCmd.Parameters.AddWithValue("@ExceptionMessage", sbErrorMessage.ToString());
                    sqlCmd.Parameters.AddWithValue("@ExceptionStackTrace", Ex.StackTrace);
                    sqlCmd.Parameters.AddWithValue("@LoggedInUserID", AppSession.GetCurrentUserId());

                    sqlCmd.ExecuteNonQuery();

                    objConn.Close();

                    if (Ex.InnerException != null)
                    {
                        LogExceptionToDB(ClassName, Method, Ex.InnerException);
                    }
                }
            }
            catch (Exception Ex1)
            {
                Logger logger = NLog.LogManager.GetCurrentClassLogger();
                logger.Log(NLog.LogLevel.Error, Ex1.Message + Ex1.StackTrace);
            }
        }
    }
}