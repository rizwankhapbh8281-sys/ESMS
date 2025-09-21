using ESMS.Interface;
using ESMS.Models;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ESMS.Pages.Master
{
    public class CityMasterModel : PageModel
    {
        public readonly IMasterService _MasterService;

        private UserManager<IdentityUser> _UserManager;

        public CityMasterModel(IMasterService masterService, UserManager<IdentityUser> UserManager)
        {
            _MasterService = masterService;

            _UserManager = UserManager;

        }
        [BindProperty]
        public CityMaster city { get; set; } = new();
        public List<StateMaster> states { get; set; }
        public List<CityMaster> Citys { get; set; } = new();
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
            states = await _MasterService.GetStates();
            Citys = await _MasterService.GetCity();

            city.created_by = _UserManager.GetUserId(User);
            if (Id > 0)
            {
                var citydata = Citys.Where(c => c.city_id == Id).FirstOrDefault();
                if (citydata != null)
                {
                   city=citydata;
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
            if (city.city_id == 0)
            {

                var normalizedName = city.city_name.ToLower();
                var getNewName = await _MasterService.GetCity();
                var newData = getNewName.Where(x => x.city_name.ToLower() == normalizedName).FirstOrDefault();
                if (newData != null)
                {
                    // _notyf.Error("Enterd Data Allready Exist");
                }
                else
                {
                    city.created_date = DateTime.Now;
                    city.created_by = _UserManager.GetUserId(User);
                    var data = await _MasterService.InsertCity(city);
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

                city.modified_date = DateTime.Now;
                city.modified_by = _UserManager.GetUserId(User);
                var data = await _MasterService.UpdateCity(city);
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

            return Redirect("/City");
        }
        public async Task<IActionResult> OnPostDelete(int Id)
        {
            // await GetMenupermission();
            var data = await _MasterService.DeleteCity(Id);
            if (data.Succeeded)
            {
                // _notyf.Success(data.Messages[0]);
            }
            else
            {
                //_notyf.Error(data.Messages[0]);
            }

            return Redirect("/City");
        }
        public async Task Reset()
        {
            ModelState.Clear();

            states = await _MasterService.GetStates();
            Citys = await _MasterService.GetCity();
            city = null;
        }

    }
}
