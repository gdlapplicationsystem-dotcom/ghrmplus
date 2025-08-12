using gHRM.Core.Utilities;
using gHRM.Core.Utilities.Constants;
using gHRM.Data.CodeFirstMigration;
using gHRM.Data.CodeFirstMigration.InfrastructureBase;
using gHRM.Data.DBDetailModels.Employee;
using gHRM.Data.DBDetailModels.Offices;
using gHRM.Data.DBDetailModels.Security;
using gHRM.Data.Repository;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace gHRM.Service
{

    public interface IKeyCloakService
    {
        Task<KeyCloakTokenResponse> GetIdToken();
        Task<KeyCloakTokenResponse> GetAccessToken();

        Task<KeyCloakTokenResponse> GetAccessToken_For_RoleAssign();
        Task<IEnumerable<SSORoleDetailModel>> GetSSORoles(string accessToken);
        Task<IEnumerable<authRoleDetailModel>> GetRoleList(string accessToken);
        Task<EmployeeAddOrEditApiModel> GetAuthEmployeeyId(string accessToken, int employeeId);
        Task<OfficeAddOrEditApiModel> GetOfficeById(string accessToken, int officeId);
        Task<SSORoleDetailModel> GetSSORole(SSOFetchRoleRequestModel model);
        Task<SSOAuthUserDetailModel> GetUserByUsername(string username, string accessToken);
        Task<KeyCloakResponse> SyncOffice(OfficeAddOrEditApiModel model, string accessToken);
        Task<KeyCloakResponse> SyncEmployee(EmployeeAddOrEditApiModel model, string accessToken);
        Task<KeyCloakResponse> SyncEmployeeUpdate(EmployeeAddOrEditApiModel model, string accessToken);
        Task<KeyCloakResponse> CreateNewUser(SSORegisterModel model, string accessToken);

        Task<KeyCloakResponse> CreateNewUser_KeyCloak(SSORegisterModel_KeyCloak model, string accessToken);

        Task<KeyCloakResponse> InactiveAuthUser(InactiveAuthUserModel model, string accessToken);
        Task<KeyCloakResponse> ChangePasswordToAuthUser(AuthUserChangePasswordModel model, string accessToken);
        Task<KeyCloakResponse> CreateNewRole(SSORoleRequestModel request);
        Task<GlobalResponse<SSOLoginUserModel>> ValidateUserToken(HttpRequestHeaders headers);

        Task<GlobalResponse<SSOLoginUserModel>> ValidateUserToken_Get(HttpRequestHeaders headers);

        Task<KeyCloakResponse> MapRoleWithAuthUser(AuthRoleMappingRequestModel request);
        Task<KeyCloakResponse> RemoveMappedRoleWithAuthUser(AuthRoleMappingRequestModel request);
        Task<string> GetPatientById(string accessToken, string PId);
        Task<string> AutocompletePatientList(string accessToken, int healthAppOfficeId, string Term, string SearchOption);

        Task<KeyCloakResponse> MapKeyCloakRoleWithAuthUser(KeyCloakAssignRoleToUser request, string token, string userid);


    }
    public class KeyCloakService : IKeyCloakService
    {
        #region Ctor
        public KeyCloakService()
        {
            // Set up the SSL/TLS protocol (optional if you need to specify a specific protocol).
            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
        }
        #endregion

        #region Public Methods

        public async Task<KeyCloakTokenResponse> GetIdToken()
        {
            try
            {
                WebClient webClient = new WebClient();

                var uri = new Uri($"{AuthServerConstants.AUTH_PATH.ToAppSettingValue()}/realms/{CommonHelper.AppProfile()}/protocol/openid-connect/auth");  
                
                webClient.Headers["Content-Type"] = "application/x-www-form-urlencoded";

                //for realm admin user
                var reqparm = new System.Collections.Specialized.NameValueCollection();

                var id = AuthServerConstants.CLIENT_ID.ToAppSettingValue();
                var u = AuthServerConstants.USERNAME.ToAppSettingValue();
                var p = AuthServerConstants.PASSWORD.ToAppSettingValue();
                //for normal user
                reqparm.Add("grant_type", "password");
               // reqparm.Add("grant_type", "authorization_code");
                reqparm.Add("client_id", AuthServerConstants.CLIENT_ID.ToAppSettingValue());
                reqparm.Add("username", AuthServerConstants.USERNAME.ToAppSettingValue());
                reqparm.Add("password", AuthServerConstants.PASSWORD.ToAppSettingValue());


                byte[] responsebytes = await webClient.UploadValuesTaskAsync(uri, "POST", reqparm);

                string responsebody = Encoding.UTF8.GetString(responsebytes);

                var keyCloakTokenResponse = new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<KeyCloakTokenResponse>(responsebody);
                keyCloakTokenResponse.IsError = keyCloakTokenResponse.error == KeyCloakErrorConstants.Error;
                keyCloakTokenResponse.Message = keyCloakTokenResponse.error_description;

                return keyCloakTokenResponse;
            }
            catch (Exception ex)
            {
                return new KeyCloakTokenResponse { IsError = true, Message = $"{ex.Message}" };
            }
        }

        public async Task<KeyCloakTokenResponse> GetAccessToken()
        {
            try
            {
                WebClient webClient = new WebClient();

                var uri = new Uri($"{AuthServerConstants.AUTH_PATH.ToAppSettingValue()}/realms/master/protocol/openid-connect/token");
               // await this.SendMailAsync("mahbub.it.grameen@gmail.com", uri.ToString(), "GetAccessToken-keyCloakService.cs");

                webClient.Headers["Content-Type"] = "application/x-www-form-urlencoded";

                //for realm admin user
                var reqparm = new System.Collections.Specialized.NameValueCollection();

                var id = AuthServerConstants.CLIENT_ID.ToAppSettingValue();
                var u = AuthServerConstants.USERNAME.ToAppSettingValue();
                var p = AuthServerConstants.PASSWORD.ToAppSettingValue();
                //for normal user
                reqparm.Add("grant_type", "password");
                reqparm.Add("client_id", AuthServerConstants.CLIENT_ID.ToAppSettingValue());
                reqparm.Add("username", AuthServerConstants.USERNAME.ToAppSettingValue());
                reqparm.Add("password", AuthServerConstants.PASSWORD.ToAppSettingValue());


                byte[] responsebytes = await webClient.UploadValuesTaskAsync(uri, "POST", reqparm);

                string responsebody = Encoding.UTF8.GetString(responsebytes);

                var keyCloakTokenResponse = new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<KeyCloakTokenResponse>(responsebody);
                keyCloakTokenResponse.IsError = keyCloakTokenResponse.error == KeyCloakErrorConstants.Error;
                keyCloakTokenResponse.Message = keyCloakTokenResponse.error_description;

                return keyCloakTokenResponse;
            }
            catch (Exception ex)
            {
                return new KeyCloakTokenResponse { IsError = true, Message = $"{ex.Message}" };
            }
        }

        public async Task<KeyCloakTokenResponse> GetAccessToken_For_RoleAssign()
        {
            try
            {
                WebClient webClient = new WebClient();

                var uri = new Uri($"{AuthServerConstants.AUTH_PATH.ToAppSettingValue()}/realms/{CommonHelper.AppProfile()}/protocol/openid-connect/token");
                // await this.SendMailAsync("mahbub.it.grameen@gmail.com", uri.ToString(), "GetAccessToken-keyCloakService.cs");

                webClient.Headers["Content-Type"] = "application/x-www-form-urlencoded";

                //for realm admin user
                var reqparm = new System.Collections.Specialized.NameValueCollection();

                var id = AuthServerConstants.CLIENT_ID.ToAppSettingValue();
                var u = AuthServerConstants.USERNAME.ToAppSettingValue();
                var p = AuthServerConstants.PASSWORD.ToAppSettingValue();
                //for normal user
                reqparm.Add("grant_type", "password");
                reqparm.Add("client_id", "ghrmapiclient");
                //reqparm.Add("client_secret", "o5MSKxLeqKJrznCvXVwfHWDv5zRd40Ui"); // Add this line
                reqparm.Add("client_secret", "o5MSKxLeqKJrznCvXVwfHWDv5zRd40Ui"); // Add this line
                reqparm.Add("username", "apiadmin1");
                reqparm.Add("password", "-01d0aa4349bf");


                byte[] responsebytes = await webClient.UploadValuesTaskAsync(uri, "POST", reqparm);

                string responsebody = Encoding.UTF8.GetString(responsebytes);

                var keyCloakTokenResponse = new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<KeyCloakTokenResponse>(responsebody);
                keyCloakTokenResponse.IsError = keyCloakTokenResponse.error == KeyCloakErrorConstants.Error;
                keyCloakTokenResponse.Message = keyCloakTokenResponse.error_description;

                return keyCloakTokenResponse;
            }
            catch (Exception ex)
            {
                return new KeyCloakTokenResponse { IsError = true, Message = $"{ex.Message}" };
            }
        }

        public async Task<IEnumerable<authRoleDetailModel>> GetRoleList(string AccessToken)
        {
            try
            {
                string responseResult;
               // var hostURI = $"{AuthServerConstants.AUTH_PATH.ToAppSettingValue()}/admin/realms/{CommonHelper.AppProfile()}/roles";
                var hostURI = $"{AuthServerConstants.AUTH_PATH.ToAppSettingValue()}/admin/realms/{CommonHelper.AppProfile()}/clients/{AuthServerConstants.ID_CLIENT_HEALTH_APP.ToAppSettingValue()}/roles"; // demu-vue-app role

              

                HttpWebRequest request = (HttpWebRequest)HttpWebRequest.Create(hostURI);
                request.Method = "GET";
                //request.ContentType = "application/x-www-form-urlencoded";
                request.Headers["Authorization"] = $"Bearer {AccessToken}";

                using (HttpWebResponse httpWebResponse = (HttpWebResponse)request.GetResponse())
                {
                    Stream dataStream = httpWebResponse.GetResponseStream();
                    StreamReader reader = new StreamReader(dataStream);
                    responseResult = await reader.ReadToEndAsync();
                    reader.Close();
                    dataStream.Close();
                }

                var role = new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<List<authRoleDetailModel>>(responseResult);

                return role;
            }
            catch (Exception ex)
            {
                return new List<authRoleDetailModel>();
            }
        }

        public async Task<SSORoleDetailModel> GetSSORole(SSOFetchRoleRequestModel model)
        {
            try
            {
                string responseResult;
                var hostURI = $"{AuthServerConstants.AUTH_PATH.ToAppSettingValue()}/admin/realms/{CommonHelper.AppProfile()}/roles/{model.RoleName}";

                if (model.IsClientRole)
                    hostURI = $"{AuthServerConstants.AUTH_PATH.ToAppSettingValue()}/admin/realms/{CommonHelper.AppProfile()}/clients/{model.AppClientId.ToAppSettingValue()}/roles/{model.RoleName}";

                //hostURI = $"{AuthServerConstants.AUTH_PATH.ToAppSettingValue()}/admin/realms/{CommonHelper.AppProfile()}/clients/{AuthServerConstants.ID_CLIENT_HR_APP_DEMO_ASP_MVC_APP.ToAppSettingValue()}/roles/{roleName}";

                HttpWebRequest request = (HttpWebRequest)HttpWebRequest.Create(hostURI);
                request.Method = "GET";
                //request.ContentType = "application/x-www-form-urlencoded";
                request.Headers["Authorization"] = $"Bearer {model.AccessToken}";

                using (HttpWebResponse httpWebResponse = (HttpWebResponse)request.GetResponse())
                {
                    Stream dataStream = httpWebResponse.GetResponseStream();
                    StreamReader reader = new StreamReader(dataStream);
                    responseResult = await reader.ReadToEndAsync();
                    reader.Close();
                    dataStream.Close();
                }

                var role = new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<SSORoleDetailModel>(responseResult);

                return role;
            }
            catch (Exception ex)
            {
                return new SSORoleDetailModel();
            }
        }

        public async Task<SSOAuthUserDetailModel> GetUserByUsername(string username, string accessToken)
        {
            try
            {
                string responseResult;
                var hostURI = $"{AuthServerConstants.AUTH_PATH.ToAppSettingValue()}/admin/realms/{CommonHelper.AppProfile()}/users?username={username}";

                HttpWebRequest request = (HttpWebRequest)HttpWebRequest.Create(hostURI);
                request.Method = "GET";
                //request.ContentType = "application/x-www-form-urlencoded";
                request.Headers["Authorization"] = $"Bearer {accessToken}";

                using (HttpWebResponse httpWebResponse = (HttpWebResponse)request.GetResponse())
                {
                    Stream dataStream = httpWebResponse.GetResponseStream();
                    StreamReader reader = new StreamReader(dataStream);
                    responseResult = await reader.ReadToEndAsync();
                    reader.Close();
                    dataStream.Close();
                }

                var userList = new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<List<SSOAuthUserDetailModel>>(responseResult);

                var userInfo = new SSOAuthUserDetailModel();
                if (userList.Any())
                {
                    userInfo = userList.FirstOrDefault();
                }

                return userInfo;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<IEnumerable<SSORoleDetailModel>> GetSSORoles(string accessToken)
        {
            try
            {
                string responseResult;
                var hostURI = $"{AuthServerConstants.AUTH_PATH.ToAppSettingValue()}/admin/realms/{CommonHelper.AppProfile()}/clients/{AuthServerConstants.ID_CLIENT_HR_APP_DEMO_ASP_MVC_APP.ToAppSettingValue()}/roles";

                HttpWebRequest request = (HttpWebRequest)HttpWebRequest.Create(hostURI);
                request.Method = "GET";
                request.ContentType = "application/x-www-form-urlencoded";
                request.Headers["Authorization"] = $"Bearer {accessToken}";

                using (HttpWebResponse httpWebResponse = (HttpWebResponse)request.GetResponse())
                {
                    Stream dataStream = httpWebResponse.GetResponseStream();
                    StreamReader reader = new StreamReader(dataStream);
                    responseResult = await reader.ReadToEndAsync();
                    reader.Close();
                    dataStream.Close();
                }

                var roles = new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<List<SSORoleDetailModel>>(responseResult);

                return roles;
            }
            catch (Exception ex)
            {
                return new List<SSORoleDetailModel>();
            }
        }        

        public async Task<OfficeAddOrEditApiModel> GetOfficeById(string accessToken, int officeId)
        {
            try
            {
                string responseResult;
                var hostURI = $"{AuthServerConstants.SYNC_API_PATH.ToAppSettingValue()}/v1/health-center/api-id/{officeId}";

                HttpWebRequest request = (HttpWebRequest)HttpWebRequest.Create(hostURI);
                request.Method = "GET";
                request.ContentType = "application/json";
                request.Headers["Authorization"] = $"Bearer {accessToken}";

                using (HttpWebResponse httpWebResponse = (HttpWebResponse)request.GetResponse())
                {
                    Stream dataStream = httpWebResponse.GetResponseStream();
                    StreamReader reader = new StreamReader(dataStream);
                    responseResult = await reader.ReadToEndAsync();
                    reader.Close();
                    dataStream.Close();
                }
                AppLog.CreateForAPICalls(hostURI.ToString() + System.Environment.NewLine + responseResult);

                responseResult = responseResult.Replace("{\"status\":200,\"object\":", "").Replace("}}", "}");
                var office = new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<OfficeAddOrEditApiModel>(responseResult);

                return office;
            }
            catch (Exception ex)
            {
                return new OfficeAddOrEditApiModel();
            }
        }

        public async Task<EmployeeAddOrEditApiModel> GetAuthEmployeeyId(string accessToken, int employeeId)
        {
            try
            {
                string responseResult;
                var hostURI = $"{AuthServerConstants.SYNC_API_PATH.ToAppSettingValue()}/v1/employee/api-id/{employeeId}";

                HttpWebRequest request = (HttpWebRequest)HttpWebRequest.Create(hostURI);
                request.Method = "GET";
                request.ContentType = "application/x-www-form-urlencoded";
                request.Headers["Authorization"] = $"Bearer {accessToken}";

                using (HttpWebResponse httpWebResponse = (HttpWebResponse)request.GetResponse())
                {
                    Stream dataStream = httpWebResponse.GetResponseStream();
                    StreamReader reader = new StreamReader(dataStream);
                    responseResult = await reader.ReadToEndAsync();
                    reader.Close();
                    dataStream.Close();
                }

                responseResult = responseResult.Replace("{\"status\":200,\"object\":", "").Replace("}}", "}");
                var employee = new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<EmployeeAddOrEditApiModel>(responseResult);

                return employee;
            }
            catch (Exception ex)
            {
                return new EmployeeAddOrEditApiModel();
            }
        }



        public async Task<GlobalResponse<SSOLoginUserModel>> ValidateUserToken_Get(HttpRequestHeaders headers)
        {
            var response = new GlobalResponse<SSOLoginUserModel> { };
            try
            {
                if (!headers.Contains("Authorization"))
                {
                    response = new GlobalResponse<SSOLoginUserModel> { IsSuccess = false, Message = "Warning, Token not exist. Please try again!" };
                    return response;
                }

                string accessToken = headers.GetValues("Authorization").FirstOrDefault();

                if (!(!string.IsNullOrWhiteSpace(accessToken) && accessToken.StartsWith("Bearer ")))
                {
                    response = new GlobalResponse<SSOLoginUserModel> { IsSuccess = false, Message = "Warning, Invalid Token!" };
                    return response;
                }

                //Get user by access token
                //var responseBody = await GetUserByAccessToken(accessToken);

                //if (string.IsNullOrWhiteSpace(responseBody))
                //{
                //    response = new GlobalResponse<SSOLoginUserModel> { IsSuccess = false, Message = "Warning, User not exist. Try again!" };
                //    return response;
                //}

                ////deserialize data
                //var userInfoResponse = new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<SSOLoginUserModel>(responseBody);

                //if (string.IsNullOrWhiteSpace(userInfoResponse.preferred_username))
                //{
                //    response = new GlobalResponse<SSOLoginUserModel> { IsSuccess = false, Message = "Warning, User not exist. Try again!" };
                //    return response;
                //}

                //response = new GlobalResponse<SSOLoginUserModel> { IsSuccess = true, Result = userInfoResponse, Message = "Success, User Found!" };

                var jwt = accessToken.Replace("Bearer ", string.Empty);

                var token = new JwtSecurityToken
                    (jwt);




                var preferredUsername = token.Claims.First(claim => claim.Type == "preferred_username").Value;



                response = new GlobalResponse<SSOLoginUserModel>
                {
                    IsSuccess = true,
                    Result = new SSOLoginUserModel
                    {
                        preferred_username = preferredUsername
                    },
                    Message = "Success, User Found!"
                };
                return response;
            }
            catch (Exception ex)
            {
                return new GlobalResponse<SSOLoginUserModel> { IsSuccess = false, Message = $"{ex.Message}" };
            }
        }

        public async Task<GlobalResponse<SSOLoginUserModel>> ValidateUserToken(HttpRequestHeaders headers)
        {
            var response = new GlobalResponse<SSOLoginUserModel> { };
            try
            {
                if (!headers.Contains("Authorization"))
                {
                    response = new GlobalResponse<SSOLoginUserModel> { IsSuccess = false, Message = "Warning, Token not exist. Please try again!" };
                    return response;
                }

                string accessToken = headers.GetValues("Authorization").FirstOrDefault();

                if (!(!string.IsNullOrWhiteSpace(accessToken) && accessToken.StartsWith("Bearer ")))
                {
                    response = new GlobalResponse<SSOLoginUserModel> { IsSuccess = false, Message = "Warning, Invalid Token!" };
                    return response;
                }

                //Get user by access token
                var responseBody = await GetUserByAccessToken(accessToken);

                if (string.IsNullOrWhiteSpace(responseBody))
                {
                    response = new GlobalResponse<SSOLoginUserModel> { IsSuccess = false, Message = "Warning, User not exist. Try again!" };
                    return response;
                }

                //deserialize data
                var userInfoResponse = new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<SSOLoginUserModel>(responseBody);

                if (string.IsNullOrWhiteSpace(userInfoResponse.preferred_username))
                {
                    response = new GlobalResponse<SSOLoginUserModel> { IsSuccess = false, Message = "Warning, User not exist. Try again!" };
                    return response;
                }

                response = new GlobalResponse<SSOLoginUserModel> { IsSuccess = true, Result = userInfoResponse, Message = "Success, User Found!" };
                return response;
            }
            catch (Exception ex)
            {
                return new GlobalResponse<SSOLoginUserModel> { IsSuccess = false, Message = $"{ex.Message}" };
            }
        }
        public async Task<KeyCloakResponse> SyncOffice(OfficeAddOrEditApiModel model, string accessToken)
        {
            var response = new KeyCloakResponse { };
            try
            {
                var wcNewUser = new WebClient();
                Uri uri = new Uri($"{AuthServerConstants.SYNC_API_PATH.ToAppSettingValue()}/v1/health-center/add");               
                wcNewUser.Headers["Content-Type"] = "application/json";
                wcNewUser.Headers["Authorization"] = $"Bearer {accessToken}";
                wcNewUser.Encoding = Encoding.UTF8;

                var requestData = new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(model);
                await wcNewUser.UploadStringTaskAsync(uri, "POST", requestData);
                string LogText = uri.ToString() + System.Environment.NewLine + requestData;
                AppLog.CreateForAPICalls(LogText);

                return new KeyCloakResponse { IsError = false, Message = "Successfull" };
            }
            catch (Exception ex)
            {
                return new KeyCloakResponse { IsError = true, Message = ex.Message };
            }
        }


        public async Task<KeyCloakResponse> SyncEmployeeUpdate(EmployeeAddOrEditApiModel model, string accessToken)
        {
            var response = new KeyCloakResponse { };
            try
            {
                var wcNewUser = new WebClient();

                Uri uri = new Uri($"{AuthServerConstants.SYNC_API_PATH.ToAppSettingValue()}/v1/employee/add");
                wcNewUser.Headers["Content-Type"] = "application/json";
                wcNewUser.Headers["Authorization"] = $"Bearer {accessToken}";
                wcNewUser.Encoding = Encoding.UTF8;

                var requestData = new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(model);

                await wcNewUser.UploadStringTaskAsync(uri, "PUT", requestData);

                return new KeyCloakResponse { IsError = false, Message = "Successfull" };
            }
            catch (Exception ex)
            {
                return new KeyCloakResponse { IsError = true, Message = ex.Message };
            }
        }

        public async Task<KeyCloakResponse> SyncEmployee(EmployeeAddOrEditApiModel model, string accessToken)
        {
            var response = new KeyCloakResponse { };
            try
            {
                var wcNewUser = new WebClient();

                Uri uri = new Uri($"{AuthServerConstants.SYNC_API_PATH.ToAppSettingValue()}/v1/employee/add");
                wcNewUser.Headers["Content-Type"] = "application/json";
                wcNewUser.Headers["Authorization"] = $"Bearer {accessToken}";
                wcNewUser.Encoding = Encoding.UTF8;

                var requestData = new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(model);

                await wcNewUser.UploadStringTaskAsync(uri, "POST", requestData);

                return new KeyCloakResponse { IsError = false, Message = "Successfull" };
            }
            catch (Exception ex)
            {
                return new KeyCloakResponse { IsError = true, Message = ex.Message };
            }
        }

        public async Task<KeyCloakResponse> CreateNewUser(SSORegisterModel model, string accessToken)
        {
            var response = new KeyCloakResponse { };
            try
            {
                var wcNewUser = new WebClient();

                Uri uri = new Uri($"{AuthServerConstants.AUTH_PATH.ToAppSettingValue()}/admin/realms/{CommonHelper.AppProfile()}/users");
                wcNewUser.Headers["Content-Type"] = "application/json";
                wcNewUser.Headers["Authorization"] = $"Bearer {accessToken}";
                wcNewUser.Encoding = Encoding.UTF8;

                var requestData = new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(model);

                await wcNewUser.UploadStringTaskAsync(uri, "POST", requestData);

                return new KeyCloakResponse { IsError = false, Message = "Successfull" };
            }
            catch (Exception ex)
            {
                var errorMsg = ex.Message;               
                if (!string.IsNullOrWhiteSpace(errorMsg) && errorMsg.Contains("409"))   
                    return new KeyCloakResponse { IsError = true, Message = "Warning, User already exist" };                
                return new KeyCloakResponse { IsError = true, Message = ex.Message };
            }
        }

        public async Task<KeyCloakResponse> CreateNewUser_KeyCloak(SSORegisterModel_KeyCloak model, string accessToken)
        {
            var response = new KeyCloakResponse { };
            try
            {
                var wcNewUser = new WebClient();

                Uri uri = new Uri($"{AuthServerConstants.AUTH_PATH.ToAppSettingValue()}/admin/realms/{CommonHelper.AppProfile()}/users");
                await this.SendMailAsync("", uri.ToString(), "CreateNewUserin KeyCloak URL");
                wcNewUser.Headers["Content-Type"] = "application/json";
                await this.SendMailAsync("", accessToken, "CreateNewUserin KeyCloak Token");
                wcNewUser.Headers["Authorization"] = $"Bearer {accessToken}";
                wcNewUser.Encoding = Encoding.UTF8;

                var requestData = new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(model);
                await this .SendMailAsync("", requestData.ToString(), " Create KeyCloak User request data ");

                await wcNewUser.UploadStringTaskAsync(uri, "POST", requestData);

                return new KeyCloakResponse { IsError = false, Message = "Successfull" };
            }
            catch (Exception ex)
            {
                var errorMsg = ex.Message;
                await this.SendMailAsync("", ex.InnerException+ex.Message+ex.Data , "Error Message in CreateNewUser_KeyCloak");
                if (!string.IsNullOrWhiteSpace(errorMsg) && errorMsg.Contains("409"))
                    return new KeyCloakResponse { IsError = true, Message = "Warning, User already exist" };

                return new KeyCloakResponse { IsError = true, Message = ex.Message };
            }
        }



        public async Task<KeyCloakResponse> InactiveAuthUser(InactiveAuthUserModel model, string accessToken)
        {
            var response = new KeyCloakResponse { };
            try
            {
                var wcNewUser = new WebClient();

                Uri uri = new Uri($"{AuthServerConstants.AUTH_PATH.ToAppSettingValue()}/admin/realms/{CommonHelper.AppProfile()}/users/{model.id}");
                wcNewUser.Headers["Content-Type"] = "application/json";
                wcNewUser.Headers["Authorization"] = $"Bearer {accessToken}";
                wcNewUser.Encoding = Encoding.UTF8;

                var requestData = new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(model);

                await wcNewUser.UploadStringTaskAsync(uri, "PUT", requestData);

                return new KeyCloakResponse { IsError = false, Message = "Successfull" };
            }
            catch (Exception ex)
            {
                return new KeyCloakResponse { IsError = true, Message = ex.Message };
            }
        }

        public async Task<KeyCloakResponse> ChangePasswordToAuthUser(AuthUserChangePasswordModel model, string accessToken)
        {
            var response = new KeyCloakResponse { };
            try
            {
                var wcNewUser = new WebClient();

                Uri uri = new Uri($"{AuthServerConstants.AUTH_PATH.ToAppSettingValue()}/admin/realms/{CommonHelper.AppProfile()}/users/{model.id}");
                wcNewUser.Headers["Content-Type"] = "application/json";
                wcNewUser.Headers["Authorization"] = $"Bearer {accessToken}";
                wcNewUser.Encoding = Encoding.UTF8;

                var requestData = new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(model);

                await wcNewUser.UploadStringTaskAsync(uri, "PUT", requestData);

                return new KeyCloakResponse { IsError = false, Message = "Successfull" };
            }
            catch (Exception ex)
            {
                return new KeyCloakResponse { IsError = true, Message = ex.Message };
            }
        }

        public async Task<KeyCloakResponse> CreateNewRole(SSORoleRequestModel request)
        {
            var response = new KeyCloakResponse { };
            try
            {
                var wcNewUser = new WebClient();
                //var idOfClient = AuthServerConstants.ID_CLIENT_HR_APP_DEMO_ASP_MVC_APP.ToAppSettingValue();

                wcNewUser.Headers["Content-Type"] = "application/json";
                wcNewUser.Headers["Authorization"] = $"Bearer {request.AccessToken}";
                wcNewUser.Encoding = Encoding.UTF8;

                //Get role creation uri list
                var uriList = GetRoleCreationUri(request);

                foreach (var uri in uriList)
                {
                    var requestData = new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(request.SSORole);
                    await wcNewUser.UploadStringTaskAsync(uri, "POST", requestData);
                }

                return new KeyCloakResponse { IsError = false, Message = "Successfull" };
            }
            catch (Exception ex)
            {
                return new KeyCloakResponse { IsError = true, Message = ex.Message };
            }
        }
               

        public async Task<KeyCloakResponse> MapRoleWithAuthUser(AuthRoleMappingRequestModel request)
        {
            var response = new KeyCloakResponse { };
            try
            {
                var wcNewUser = new WebClient();
                wcNewUser.Headers[HttpRequestHeader.ContentType] = "application/json";
                wcNewUser.Headers["Authorization"] = $"Bearer {request.AccessToken}";
                wcNewUser.Encoding = Encoding.UTF8;

                //Get role creation uri list
                var uri = GetAuthRoleMappingUri(request);
                if (uri == null)
                    return new KeyCloakResponse { IsError = true, Message = "Mapping Uri not found." };

                var requestData = Newtonsoft.Json.JsonConvert.SerializeObject(request.AuthRoles);
                //new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(request.AuthRoles);
                await wcNewUser.UploadStringTaskAsync(uri, "POST", requestData);

                return new KeyCloakResponse { IsError = false, Message = "Successfull" };
            }
            catch (Exception ex)
            {
                return new KeyCloakResponse { IsError = true, Message = ex.Message };
            }
        }

        public async Task<KeyCloakResponse> RemoveMappedRoleWithAuthUser(AuthRoleMappingRequestModel request)
        {
            var response = new KeyCloakResponse { };
            try
            {
                var wcNewUser = new WebClient();
                wcNewUser.Headers[HttpRequestHeader.ContentType] = "application/json";
                wcNewUser.Headers["Authorization"] = $"Bearer {request.AccessToken}";
                wcNewUser.Encoding = Encoding.UTF8;

                var uri = GetAuthRoleMappingUri(request);
                if (uri == null)
                    return new KeyCloakResponse { IsError = true, Message = "Mapping Uri not found." };

                var requestData = Newtonsoft.Json.JsonConvert.SerializeObject(request.AuthRoles);                
                await wcNewUser.UploadStringTaskAsync(uri, "DELETE", requestData);

                return new KeyCloakResponse { IsError = false, Message = "Successfull" };
            }
            catch (Exception ex)
            {
                return new KeyCloakResponse { IsError = true, Message = "Error on removing role" };
            }
        }



        public async Task<KeyCloakResponse> MapKeyCloakRoleWithAuthUser(KeyCloakAssignRoleToUser request, string token, string userid )
        {
            var response = new KeyCloakResponse { };
            try
            {
                var wcNewUser = new WebClient();
                wcNewUser.Headers[HttpRequestHeader.ContentType] = "application/json";
                wcNewUser.Headers["Authorization"] = $"Bearer {token}";
                wcNewUser.Encoding = Encoding.UTF8;

                //Get role creation uri list
               // var uri = new Uri($"{AuthServerConstants.AUTH_PATH.ToAppSettingValue()}/admin/realms/{CommonHelper.AppProfile()}/users/{userid}/role-mappings/realm");
                var uri = new Uri($"{AuthServerConstants.AUTH_PATH.ToAppSettingValue()}/admin/realms/{CommonHelper.AppProfile()}/users/{userid}/role-mappings/clients/{AuthServerConstants.ID_CLIENT_HEALTH_APP.ToAppSettingValue()}");
                if (uri == null)
                    return new KeyCloakResponse { IsError = true, Message = "Mapping Uri not found." };


               // var requestData = Newtonsoft.Json.JsonConvert.SerializeObject(request);
                //new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(request.AuthRoles);
                // await wcNewUser.UploadStringTaskAsync(uri, "POST", "[{ 'id':'2127b3f2-fcb2-4b09-514-073bba25f290','name':'DMF_ENT'}]");

                // Create a list with the desired payload structure
                var payload = new List<KeycloakPayloadItem>
                {
                    new KeycloakPayloadItem
                    {
                        id = request.id,
                        name = request.name
                    }
                };

                // Serialize the payload to JSON
                var requestData = Newtonsoft.Json.JsonConvert.SerializeObject(payload);

                // Send the JSON payload in the request
                await wcNewUser.UploadStringTaskAsync(uri, "POST", requestData);

                return new KeyCloakResponse { IsError = false, Message = "Successfull" };
            }
            catch (Exception ex)
            {
                return new KeyCloakResponse { IsError = true, Message = ex.Message };
            }
        }


        #endregion

        #region Private Methods


        private Uri GetAuthRoleMappinRemoveUri(AuthRoleMappingRemoveModel request)
        {
            try
            {
                Uri uri = null;
                if (!request.ClientRole) // if realm role
                {
                    uri = new Uri($"{AuthServerConstants.AUTH_PATH.ToAppSettingValue()}/admin/realms/{CommonHelper.AppProfile()}/users/{request.IdOfUser}/role-mappings/realm");
                    return uri;
                }

                //if client role                
                uri = new Uri($"{AuthServerConstants.AUTH_PATH.ToAppSettingValue()}/admin/realms/{CommonHelper.AppProfile()}/users/{request.IdOfUser}/role-mappings/clients/demo-vue-app"); //{request.IdOfClient}
                return uri;
            }
            catch
            {
                return null;
            }
        }

        private Uri GetAuthRoleMappingUri(AuthRoleMappingRequestModel request)
        {
            try
            {
                Uri uri = null;
                if (!request.ClientRole) // if realm role
                {
                    uri = new Uri($"{AuthServerConstants.AUTH_PATH.ToAppSettingValue()}/admin/realms/{CommonHelper.AppProfile()}/users/{request.IdOfUser}/role-mappings/realm");
                    return uri;
                }

                //if client role                
                uri = new Uri($"{AuthServerConstants.AUTH_PATH.ToAppSettingValue()}/admin/realms/{CommonHelper.AppProfile()}/users/{request.IdOfUser}/role-mappings/clients/{request.IdOfClient}");
                return uri;
            }
            catch
            {
                return null;
            }
        }

        private List<Uri> GetRoleCreationUri(SSORoleRequestModel request)
        {
            try
            {
                List<Uri> uriList = new List<Uri>();
                if (!request.SSORole.clientRole) // if realm role
                {
                    var uri = new Uri($"{AuthServerConstants.AUTH_PATH.ToAppSettingValue()}/admin/realms/{CommonHelper.AppProfile()}/roles");
                    uriList.Add(uri);

                    return uriList;
                }

                foreach (var idofClient in request.AppClientIDs) //if client role
                {
                    var idofAppClient = idofClient.ToAppSettingValue();
                    var uri = new Uri($"{AuthServerConstants.AUTH_PATH.ToAppSettingValue()}/admin/realms/{CommonHelper.AppProfile()}/clients/{idofAppClient}/roles");
                    uriList.Add(uri);
                }

                return uriList;
            }
            catch
            {
                return new List<Uri>();
            }
        }

        private async Task<string> GetUserByAccessToken(string accessToken)
        {

            string responseResult;
            var hostURI = $"{AuthServerConstants.AUTH_PATH.ToAppSettingValue()}/realms/{CommonHelper.AppProfile()}/protocol/openid-connect/userinfo";

            HttpWebRequest request = (HttpWebRequest)HttpWebRequest.Create(hostURI);

            // Set up the SSL/TLS protocol (optional if you need to specify a specific protocol).
            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;


            // If your server has a specific SSL certificate validation callback (not recommended for production), you can set it here.
            // ServicePointManager.ServerCertificateValidationCallback = YourCertificateValidationCallback;

            request.Method = "GET";
            request.ContentType = "application/x-www-form-urlencoded";
            request.Headers["Authorization"] = accessToken;

            using (HttpWebResponse httpWebResponse = (HttpWebResponse)request.GetResponse())
            {
                Stream dataStream = httpWebResponse.GetResponseStream();
                StreamReader reader = new StreamReader(dataStream);
                responseResult = await reader.ReadToEndAsync();
                reader.Close();
                dataStream.Close();
            }

            return responseResult;
        }

        public async Task<string> GetPatientById(string accessToken, string PId)
        {
            try
            {
                string responseResult;
                var hostURI = $"{AuthServerConstants.SYNC_API_PATH.ToAppSettingValue()}/v1/patient/by-pid/{PId}";

                HttpWebRequest request = (HttpWebRequest)HttpWebRequest.Create(hostURI);
                request.Method = "GET";
                request.ContentType = "application/x-www-form-urlencoded";
                request.Headers["Authorization"] = $"Bearer {accessToken}";

                using (HttpWebResponse httpWebResponse = (HttpWebResponse)request.GetResponse())
                {
                    Stream dataStream = httpWebResponse.GetResponseStream();
                    StreamReader reader = new StreamReader(dataStream);
                    responseResult = await reader.ReadToEndAsync();
                    reader.Close();
                    dataStream.Close();
                }
                return responseResult;
            }
            catch (Exception ex)
            {
                return "";
            }
        }

        public async Task<string> AutocompletePatientList(string accessToken, int healthAppOfficeId, string Term, string SearchOption)
        {
            try
            {
                string responseResult;
                var hostURI = $"{AuthServerConstants.SYNC_API_PATH.ToAppSettingValue()}/v1/patient/patient-ids/{SearchOption}/{Term}/{healthAppOfficeId}";

                HttpWebRequest request = (HttpWebRequest)HttpWebRequest.Create(hostURI);
                request.Method = "GET";
                request.ContentType = "application/x-www-form-urlencoded";
                request.Headers["Authorization"] = $"Bearer {accessToken}";

                using (HttpWebResponse httpWebResponse = (HttpWebResponse)request.GetResponse())
                {
                    Stream dataStream = httpWebResponse.GetResponseStream();
                    StreamReader reader = new StreamReader(dataStream);
                    responseResult = await reader.ReadToEndAsync();
                    reader.Close();
                    dataStream.Close();
                }
                AppLog.CreateForAPICalls(hostURI.ToString() + System.Environment.NewLine + responseResult);
                return responseResult;
            }
            catch (Exception ex)
            {
                return "";
            }
        }
        #endregion

        #region

        private void SendMail(string toAddress, string mailBody, string subject)
        {
            try
            {
                var mailMessage = new MailMessage();
                toAddress = ConfigurationManager.AppSettings["messageTo"];
                mailMessage.To.Add(toAddress);
                const string style = "<p style=" + "font-family:Cambria;font-size:11pt" + ">";//Calibri
                mailMessage.Body = style + mailBody + "</p>";
                mailMessage.IsBodyHtml = true;
                mailMessage.Subject = subject;               
                var fromMessage = ConfigurationManager.AppSettings["messageFrom"];
                mailMessage.From = new MailAddress(fromMessage);
                var client = new SmtpClient();
                var smtpHost = ConfigurationManager.AppSettings["smtpHost"];
                client.Host = smtpHost; //Set your smtp host address

                var portId = ConfigurationManager.AppSettings["portID"];

                client.Port = Convert.ToInt32(portId); // Set your smtp port address
                client.DeliveryMethod = SmtpDeliveryMethod.Network;
                client.EnableSsl = true;

                var credentialId = ConfigurationManager.AppSettings["credentialID"];
                var credentialPassword = ConfigurationManager.AppSettings["credentialPassword"];

                client.Credentials = new NetworkCredential(credentialId, credentialPassword); //account name and password

                client.Send(mailMessage);
            }
            catch(Exception ex)
            {

            }
        }

        public Task SendMailAsync(string toAddress, string mailBody, string subject)
        {
            return Task.Run(() => SendMail(toAddress, mailBody, subject));
        }
        #endregion
    }
}
