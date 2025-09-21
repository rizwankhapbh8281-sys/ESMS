using ESMS.Interface;
using ESMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ESMS.Pages.Master
{
    public class countryMasterModel : PageModel
    {
       
            public readonly IMasterService _MasterService;


            private UserManager<IdentityUser> _UserManager;
            public countryMasterModel(IMasterService masterService, UserManager<IdentityUser> UserManager
                )
            {
                _MasterService = masterService;
                _UserManager = UserManager;
            }
            public string userId { get; set; }
            public string SumMenuName { get; set; }
            [BindProperty]
            public CountryMaster country { get; set; } = new();
            public List<CountryMaster> countries { get; set; } = new();

            public string value { get; set; } = "Save";

            [Parameter]
            public int Id { get; set; }
            public async Task OnGetAsync(int Id)
            {
                var user = _UserManager.GetUserId(User);

                
                countries = await _MasterService.GetCountries();
                country.created_by = user;
                if (Id > 0)
                {
                    var countrydata = countries.Where(c => c.country_id == Id).FirstOrDefault();
                    if (countrydata != null)
                    {
                       country= countrydata;
                    }
                    value = "Update";
                }
            }
            //public async Task GetMenupermission()
            //{
            //    var UserName = "";
            //    var RoleName = "";
            //    var user = _UserManager.GetUserId(User);
            //    GetRoleByUserIDService obj = new GetRoleByUserIDService();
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

                if (ModelState.IsValid)
                {

                    if (country.country_id == 0)
                    {
                        var normalizedCountryName = country.country_name.ToLower();
                        var getCountry = await _MasterService.GetCountries();
                        var newCountry = getCountry.Where(x => x.country_name.ToLower() == normalizedCountryName).FirstOrDefault();
                        if (newCountry != null)
                        {
                           
                        }
                        else
                        {
                            country.created_date = DateTime.Now;
                            country.created_by = user;
                            var data = await _MasterService.InsertCountry(country);

                            
                        }
                    }
                    else
                    {

                        country.modified_date = DateTime.Now;
                        country.modified_by = user;
                        var data = await _MasterService.UpdateCountry(country);
                        
                    }

                }

                return Redirect("/Country");
            }
        public async Task<IActionResult> OnPostDelete(int Id)
        {
            //await GetMenupermission();
            var data = await _MasterService.DeleteCountry(Id);
            if (data.Succeeded)
            {
                //_notyfService.Success(data.Messages[0]);
            }
            else
            {
                //_notyfService.Error(data.Messages[0]);
            }
            return Redirect("/Country");
        }
    }
}
    