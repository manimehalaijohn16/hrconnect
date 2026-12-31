using AutoMapper;
using Eng360Web.Models.Domain;
using Eng360Web.Models.Repository.Imp;
using Eng360Web.Models.Utility;
using Eng360Web.Models.ViewModel;
using NLog;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Linq;

namespace Eng360Web.Models.Repository.Interface
{
    public class UserRepository : IUserRepository
    {
        Eng360DemoEntities Eng360DB = new Eng360DemoEntities();
        Logger logger = LogManager.GetCurrentClassLogger();


        public UserViewModel ValidateUserLogin(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                return null;
            }

            string cleanUsername = username.Trim();
            string cleanPassword = password;
            string legacyKey = ConfigurationManager.AppSettings["PtStK"];

            logger.Info("ValidateUserLogin attempt: " + cleanUsername);

            // Collect candidate accounts matching username, case-insensitive username, prefix, or EmpID
            var candidates = Eng360DB.eng_users
                .Where(a => a.UserName == cleanUsername || a.UserName.ToLower() == cleanUsername.ToLower())
                .ToList();

            if (!candidates.Any())
            {
                candidates = Eng360DB.eng_users
                    .Where(a => a.IsActive == 1)
                    .ToList()
                    .Where(a => !string.IsNullOrEmpty(a.UserName) && (a.UserName.ToLower().StartsWith(cleanUsername.ToLower() + "@") || a.UserName.Split('@')[0].Equals(cleanUsername, StringComparison.OrdinalIgnoreCase)))
                    .OrderByDescending(a => a.UserID)
                    .ToList();
            }

            if (!candidates.Any())
            {
                string normId = cleanUsername.Replace(" ", "").ToLower();
                var empProfile = Eng360DB.eng_employee_profile
                    .ToList()
                    .FirstOrDefault(e => !string.IsNullOrEmpty(e.EmpID) && e.EmpID.Trim().Replace(" ", "").ToLower() == normId);

                if (empProfile != null)
                {
                    candidates = Eng360DB.eng_users
                        .Where(a => a.EmpID == empProfile.UserID && a.IsActive == 1)
                        .OrderByDescending(a => a.UserID)
                        .ToList();
                }
            }

            eng_users user = null;
            bool needsRehash = false;

            foreach (var candidate in candidates)
            {
                bool rehashFlag;
                if (PasswordSecurityHelper.VerifyPassword(cleanPassword, candidate.Password, legacyKey, out rehashFlag))
                {
                    user = candidate;
                    needsRehash = rehashFlag;
                    break;
                }
            }

            if (user == null)
            {
                return null;
            }

            // Transparently upgrade legacy AES-encrypted password to PBKDF2-SHA256 on successful login
            if (needsRehash)
            {
                try
                {
                    user.Password = PasswordSecurityHelper.HashPassword(cleanPassword);
                    user.UpdatedDate = DateTime.Now;
                    Eng360DB.SaveChanges();
                }
                catch (Exception ex)
                {
                    logger.Warn(ex, "Could not transparently rehash legacy password for UserID " + user.UserID);
                }
            }

            try
            {
                UserViewModel userViewModel = Mapper.Map<UserViewModel>(user);
                return userViewModel;
            }
            catch (Exception e)
            {
                logger.Error(e.Message);
                logger.Error(e.InnerException);
                return null;
            }
        }

        public List<ModuleViewModel> GetModuleNames(int userID)
        {
            var user = Eng360DB.eng_users.Where(a => a.UserID == userID).FirstOrDefault();
            var activePermission = user.eng_usergroup.eng_permission.Where(p => p.Access > 0).ToList();
            var Modules = activePermission.Select(m => m.eng_module).ToList<eng_module>();
            var result = Mapper.Map<List<ModuleViewModel>>(Modules);
            return result;
        }

        public List<PermissionViewModel> getAllPermissions()
        {
            var Permn = Eng360DB.eng_permission.ToList();
            var result = Mapper.Map<List<PermissionViewModel>>(Permn);
            return result;
        }

        public List<ModuleViewModel> GetAllModules()
        {
            var modules = Eng360DB.eng_module.ToList();
            var result = Mapper.Map<List<ModuleViewModel>>(modules);
            return result;
        }

        //public int CreateMenu(PermissionViewModel perm)
        //{
        //    var res = 0;
        //    var chk = Eng360DB.eng_permission.Where(a => a.GroupID == perm.GroupID && a.ModuleID == perm.ModuleID).FirstOrDefault();

        //    if (chk == null)
        //    {
        //        var db_perm = Mapper.Map<eng_permission>(perm);
        //        Eng360DB.eng_permission.Add(db_perm);
        //       res= Eng360DB.SaveChanges();
        //    }
        //    else
        //    {
        //        res = -1;
        //    }
        //    return res;
        //}

        public int DeleteMenu(int permID)
        {
            var _db_perm = Eng360DB.eng_permission.First(a => a.PermissionID == permID);
            Eng360DB.eng_permission.Remove(_db_perm);
            return Eng360DB.SaveChanges();
        }


        public int CreateUser(UserViewModel user)
        {

            var _db_user = Mapper.Map<eng_users>(user);

            Eng360DB.eng_users.Add(_db_user);
            return Eng360DB.SaveChanges();
        }

        public int SaveUser(UserViewModel user)
        {
            logger.Info("Edit trace:12");
            var edituser = Eng360DB.eng_users.Find(user.UserID);
            logger.Info("Edit trace:13");
            edituser.UserName = user.UserName;
            edituser.DisplayName = user.DisplayName;
            edituser.Password = user.Password;
            edituser.GroupID = user.GroupID;
            edituser.UpdatedBy = user.UpdatedBy;
            edituser.UpdatedDate = user.UpdatedDate;
            edituser.CreatedDate = null;
            edituser.Otp = user.Otp;
            logger.Info("Edit trace:14");
            var genTime = user.Otp_generate_time;
            logger.Info("Edit trace:15");
            DateTime geneTime = Convert.ToDateTime(genTime);
            edituser.Otp_generate_time = null;
            logger.Info("Edit trace:16");
            Eng360DB.Entry(edituser).State = EntityState.Modified;

            return Eng360DB.SaveChanges();


        }

        public int DeactivateUser(int userID)
        {
            var _db_user = Eng360DB.eng_users.First(a => a.UserID == userID);


            _db_user.IsActive = 0;

            // Eng360DB.eng_users.Remove(_db_user);
            Eng360DB.Entry(_db_user).State = EntityState.Modified;

            return Eng360DB.SaveChanges();
        }
        public int ActivateUser(int userID)
        {
            var _db_user = Eng360DB.eng_users.First(a => a.UserID == userID);


            _db_user.IsActive = 1;

            // Eng360DB.eng_users.Remove(_db_user);
            Eng360DB.Entry(_db_user).State = EntityState.Modified;

            return Eng360DB.SaveChanges();
        }
        public int DeleteUser(int userID)
        {
            var _db_user = Eng360DB.eng_users.First(a => a.UserID == userID);


            _db_user.IsActive = 0;

            // Eng360DB.eng_users.Remove(_db_user);
            Eng360DB.Entry(_db_user).State = EntityState.Modified;

            return Eng360DB.SaveChanges();
        }
        public UserViewModel getUser(int userID)
        {
            eng_users eng_users = Eng360DB.eng_users.Find(userID);

            return Mapper.Map<UserViewModel>(eng_users);
        }

        public List<UserViewModel> getAllUsers()
        {
            var eng_users = Eng360DB.eng_users.ToList();
            var lstUserView = Mapper.Map<List<UserViewModel>>(eng_users);
            return lstUserView;
        }

        public List<GroupViewModel> getUsergroups()
        {
            var eng_usergroup = Eng360DB.eng_usergroup.ToList();
            var lstGroupView = Mapper.Map<List<GroupViewModel>>(eng_usergroup);
            return lstGroupView;
        }

        public List<EmployeeViewModel> getEmployees()
        {
            var eng_employee_profile = Eng360DB.eng_employee_profile.ToList();
            var lstEmployeeView = Mapper.Map<List<EmployeeViewModel>>(eng_employee_profile);
            foreach (var emps in lstEmployeeView)
            {
                emps.FullName = emps.FirstName + ' ' + emps.LastName;

            }
            return lstEmployeeView;
        }

        public bool chkUser(string username)
        {
            try
            {
                var user = Eng360DB.eng_users.Where(a => a.UserName == username && a.IsActive == 1).SingleOrDefault();
                if (user == null)
                    return false;
                else
                    return true;
            }
            catch
            {
                return false;
            }
        }

        public int CreateMenu(int groupid, List<int> moduleNames)
        {
            var modules = Eng360DB.eng_permission.Where(a => a.GroupID == groupid).ToList();

            foreach (var mods in modules)
            {
                var delmod = Eng360DB.eng_permission.First(a => a.PermissionID == mods.PermissionID);
                Eng360DB.eng_permission.Remove(delmod);
            }
            if (moduleNames != null)
            {
                foreach (var mod in moduleNames)
                {
                    eng_permission domainPer = new eng_permission();
                    domainPer.GroupID = groupid;
                    domainPer.ModuleID = mod;
                    domainPer.Access = 1;
                    Eng360DB.eng_permission.Add(domainPer);
                }
            }

            return Eng360DB.SaveChanges();
        }

        public List<ModuleViewModel> GetModuleNames(int userID, int offboardingFlag)
        {
            var user = Eng360DB.eng_users.Where(a => a.UserID == userID).FirstOrDefault();
            var activePermission = new List<eng_permission>();
            if (offboardingFlag == 1)
            {
                activePermission = user.eng_usergroup.eng_permission.Where(p => p.Access > 0 || p.eng_module.ModuleName == "Exit Feedback").ToList();

            }
            else
            {
                activePermission = user.eng_usergroup.eng_permission.Where(p => p.Access > 0).ToList();
            }
            var Modules = activePermission.Select(m => m.eng_module).ToList<eng_module>();
            var result = Mapper.Map<List<ModuleViewModel>>(Modules);
            return result;
        }


    }

}