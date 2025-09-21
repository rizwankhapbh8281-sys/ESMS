using ESMS.Models;

namespace ESMS.Interface
{
    public interface IMasterService
    {
        public Task<List<CountryMaster>> GetCountries();
        public Task<Result<int>> InsertCountry(CountryMaster country);
        public Task<Result<int>> UpdateCountry(CountryMaster country);
        public Task<Result<int>> DeleteCountry(int Id);

        public Task<List<RoleMaster>> GetRole();
        public Task<Result<int>> InsertRole(RoleMaster Role);
        public Task<Result<int>> UpdateRole(RoleMaster Role);
        public Task<Result<int>> DeleteRole(int Id);

        public Task<List<StateMaster>> GetStates();
        public Task<Result<int>> InsertState(StateMaster state);
        public Task<Result<int>> UpdateState(StateMaster state);
        public Task<Result<int>> DeleteState(int Id);

        public Task<List<CityMaster>> GetCity();
        public Task<Result<int>> InsertCity(CityMaster City);
        public Task<Result<int>> UpdateCity(CityMaster City);
        public Task<Result<int>> DeleteCity(int Id);

        public Task<List<MenuMaster>> GetMenu();
        public Task<Result<int>> InsertMenu(MenuMaster Menu);
        public Task<Result<int>> UpdateMenu(MenuMaster Menu);
        public Task<Result<int>> DeleteMenu(int Id);

        public Task<List<SubMenuMaster>> GetSubMenu();
        public Task<Result<int>> InsertSubMenu(SubMenuMaster SubMenu);
        public Task<Result<int>> UpdateSubMenu(SubMenuMaster SubMenu);
        public Task<Result<int>> DeleteSubMenu(int Id);

    }
}
