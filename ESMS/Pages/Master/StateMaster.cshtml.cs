using ESMS.Interface;
using ESMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ESMS.Pages.Master
{
    public class StateMasterModel : PageModel
    {
     
            public readonly IMasterService _MasterService;
          
            private UserManager<IdentityUser> _UserManager;
           
            public StateMasterModel(IMasterService masterService,  UserManager<IdentityUser> UserManager)
            {
                _MasterService = masterService;
                
                _UserManager = UserManager;
                
            }
            [BindProperty]
            public StateMaster state { get; set; } = new();
            public List<CountryMaster> countries { get; set; }
            public List<StateMaster> states { get; set; } = new();
            [Parameter]
            public int Id { get; set; }
            public string value { get; set; } = "Save";
            public int submenuId { get; set; }
            public string userId { get; set; }
            public string SumMenuName { get; set; }
            //public List<SubMenu> subMenus { get; set; } = new();
            //public MenuPermission Permission { get; set; }
            public async Task OnGetAsync(int Id)
            {


               // await GetMenupermission();
                countries = await _MasterService.GetCountries();
                states = await _MasterService.GetStates();

                state.created_by = _UserManager.GetUserId(User);
                if (Id > 0)
                {
                    var statedata = states.Where(c => c.state_id == Id).FirstOrDefault();
                    if (statedata != null)
                    {
                        state.state_id = statedata.state_id;
                        state.state_name = statedata.state_name;
                        state.country_id = statedata.country_id;

                        state.created_by = statedata.created_by;
                        state.created_date = statedata.created_date;
                    }
                    value = "Update";
                }
            }
            //public async Task GetMenupermission()
            //{
            //    var UserName = "";
            //    var RoleName = "";
            //    var user = _UserManager.GetUserId(User);
            //   // GetRoleByUserIDService obj = new GetRoleByUserIDService();
            //    var Roledt = obj.GetUsersRoleByUser(user);
            //    if (Roledt.Rows.Count > 0)
            //    {
            //        var RoleId = Roledt.Rows[0]["RoleId"].ToString();
            //        UserName = Roledt.Rows[0]["NormalizedUserName"].ToString();
            //        RoleName = Roledt.Rows[0]["NormalizedName"].ToString();
            //        if (RoleId != null)
            //        {
            //            userId = RoleId;
            //        }
            //        else
            //        {
            //            userId = user;
            //        }
            //    }
            //    else
            //    {
            //        userId = user;
            //    }
            //    string fullUrl = HttpContext.Request.Path.Value ?? "";
            //    string[] urlParts = fullUrl.TrimStart('/').Split('/');
            //    SumMenuName = urlParts[0];

            //    subMenus = await _MasterService.GetSubMenu();
            //    var submenu = subMenus.FirstOrDefault(x =>
            //        x.sub_menu_url.Equals(SumMenuName, StringComparison.OrdinalIgnoreCase));
            //    submenuId = submenu?.sub_menu_id ?? 0;
            //    if (UserName == "ADMIN" || RoleName == "ADMINISTRATOR")
            //    {
            //        Permission = new MenuPermission
            //        {
            //            IsCreated = true,
            //            IsEdit = true,
            //            IsDeleted = true,
            //            IsPrint = true,
            //        };
            //    }
            //    else
            //    {
            //        Permission = await _userPrivilegesRepository.GetUserPermission(userId, submenuId)
            //        ?? new MenuPermission
            //        {
            //            IsCreated = false,
            //            IsEdit = false,
            //            IsDeleted = false,
            //            IsPrint = false,

            //        };
            //    }

            //}
            public async Task<IActionResult> OnPostAsync()
            {
                var user = _UserManager.GetUserId(User);
                //await GetMenupermission();
                if (state.state_id == 0)
                {

                    var normalizedName = state.state_name.ToLower();
                    var getNewName = await _MasterService.GetStates();
                    var newData = getNewName.Where(x => x.state_name.ToLower() == normalizedName).FirstOrDefault();
                    if (newData != null)
                    {
                       // _notyf.Error("Enterd Data Allready Exist");
                    }
                    else
                    {
                        state.created_date = DateTime.Now;
                        state.created_by = _UserManager.GetUserId(User);
                        var data = await _MasterService.InsertState(state);
                        if (data.Succeeded)
                        {
                            //_notyf.Success(data.Messages[0]);
                        }
                        else
                        {
                            //_notyf.Error(data.Messages[0]);
                        }

                    }
                }
                else
                {

                    state.modified_date = DateTime.Now;
                    state.modified_by = _UserManager.GetUserId(User);
                    var data = await _MasterService.UpdateState(state);
                    if (data.Succeeded)
                    {
                        //_notyf.Success(data.Messages[0]);
                    }
                    else
                    {
                        //_notyf.Error(data.Messages[0]);
                    }

                }

                await Reset();

                return Redirect("/State");
            }
            public async Task<IActionResult> OnPostDelete(int Id)
            {
               // await GetMenupermission();
                var data = await _MasterService.DeleteState(Id);
                if (data.Succeeded)
                {
                   // _notyf.Success(data.Messages[0]);
                }
                else
                {
                    //_notyf.Error(data.Messages[0]);
                }

                return Redirect("/State");
            }
            public async Task Reset()
            {
                ModelState.Clear();

                countries = await _MasterService.GetCountries();
                states = await _MasterService.GetStates();
                state = null;
            }
        
    }
}

