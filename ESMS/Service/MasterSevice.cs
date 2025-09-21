using ESMS.Interface;
using ESMS.Models;

namespace ESMS.Service
{
    public class MasterSevice :IMasterService
    {
        public readonly IGenericRepository<CountryMaster> _countryRepository;
        public readonly IGenericRepository<RoleMaster> _roleRepository;
        public readonly IGenericRepository<StateMaster> _stateRepository;
        public readonly IGenericRepository<CityMaster> _cityRepository;
        public readonly IGenericRepository<MenuMaster> _menuRepository;
        public readonly IGenericRepository<SubMenuMaster> _subMenuRepository;
        public MasterSevice(
            IGenericRepository<CountryMaster> countryMaster,
            IGenericRepository<RoleMaster> RoleMaster,
            IGenericRepository<StateMaster> StateMaster,
            IGenericRepository<CityMaster> cityMaster,
            IGenericRepository<MenuMaster> menuMaster,
            IGenericRepository<SubMenuMaster> subMenuMaster
            )
        {
            _countryRepository = countryMaster;
            _roleRepository = RoleMaster;
            _stateRepository = StateMaster;
            _cityRepository = cityMaster;
            _menuRepository = menuMaster;
            _subMenuRepository = subMenuMaster;
        }



        public async Task<List<CountryMaster>> GetCountries()
        {


            var data = await _countryRepository.GetAllAsync();
            return data.ToList();


        }

        public async Task<Result<int>> InsertCountry(CountryMaster country)
        {
            try
            {
                await _countryRepository.AddAsync(country);
                return await Result<int>.SuccessAsync(country.country_id, "Country Saved");
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<Result<int>> UpdateCountry(CountryMaster country)
        {
            await _countryRepository.UpdateAsync(country);
            return await Result<int>.SuccessAsync(country.country_id, "Country Update");
        }

        public async Task<Result<int>> DeleteCountry(int Id)
        {
            try
            {

                var data = await _countryRepository.GetByIdAsync(Id);
                if (data == null)
                {
                    return await Result<int>.FailAsync("Country not found");
                }
                //var isUsed = await _stateRepository.AnyAsync(x => x.country_id == Id);

                //if (isUsed)
                //{
                //    return await Result<int>.FailAsync("Cannot delete. This Country  is linked with State Master.");
                //}
                await _countryRepository.DeleteAsync(data);
                return await Result<int>.SuccessAsync("Country Deleted");
            }
            catch (Exception ex)
            {

                return await Result<int>.FailAsync($"Error while deleting Country: {ex.Message}");
            }
        }

        public async Task<List<RoleMaster>> GetRole()
        {


            var data = await _roleRepository.GetAllAsync();
            return data.ToList();


        }

        public async Task<Result<int>> InsertRole(RoleMaster roleMaster)
        {
            try
            {
                await _roleRepository.AddAsync(roleMaster);
                return await Result<int>.SuccessAsync(roleMaster.role_id, "Role Saved");
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<Result<int>> UpdateRole(RoleMaster roleMaster)
        {
            await _roleRepository.UpdateAsync(roleMaster);
            return await Result<int>.SuccessAsync(roleMaster.role_id, "Role Update");
        }

        public async Task<Result<int>> DeleteRole(int Id)
        {
            try
            {

                var data = await _roleRepository.GetByIdAsync(Id);
                if (data == null)
                {
                    return await Result<int>.FailAsync("Role not found");
                }
                //var isUsed = await _stateRepository.AnyAsync(x => x.country_id == Id);

                //if (isUsed)
                //{
                //    return await Result<int>.FailAsync("Cannot delete. This Country  is linked with State Master.");
                //}
                await _roleRepository.DeleteAsync(data);
                return await Result<int>.SuccessAsync("Role Deleted");
            }
            catch (Exception ex)
            {

                return await Result<int>.FailAsync($"Error while deleting Role: {ex.Message}");
            }
        }

        public async Task<List<StateMaster>> GetStates()
        {
            try
            {

                var data = await _stateRepository.GetAllAsync();
                return data.ToList();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<Result<int>> InsertState(StateMaster state)
        {
            await _stateRepository.AddAsync(state);
            return await Result<int>.SuccessAsync(state.state_id, "State Saved");
        }

        public async Task<Result<int>> UpdateState(StateMaster state)
        {
            await _stateRepository.UpdateAsync(state);
            return await Result<int>.SuccessAsync(state.state_id, "State Update");
        }

        public async Task<Result<int>> DeleteState(int Id)
        {
            try
            {

                var data = await _stateRepository.GetByIdAsync(Id);
                if (data == null)
                {
                    return await Result<int>.FailAsync("State not found");
                }
                ////var isUsed = await _partyLedgerRepository.AnyAsync(x => x.state_id == Id);

                //if (isUsed)
                //{
                //    return await Result<int>.FailAsync("Cannot delete. This State  is linked with Party Ledger Master.");
                //}
                await _stateRepository.DeleteAsync(data);
                return await Result<int>.SuccessAsync("State Deleted");
            }
            catch (Exception ex)
            {

                return await Result<int>.FailAsync($"Error while deleting State: {ex.Message}");
            }
        }

        public async Task<List<CityMaster>> GetCity()
        {
            try
            {

                var data = await _cityRepository.GetAllAsync();
                return data.ToList();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<Result<int>> InsertCity(CityMaster City)
        {
            await _cityRepository.AddAsync(City);
            return await Result<int>.SuccessAsync(City.city_id, "City Saved");
        }

        public async Task<Result<int>> UpdateCity(CityMaster City)
        {
            await _cityRepository.UpdateAsync(City);
            return await Result<int>.SuccessAsync(City.city_id, "State Update");
        }

        public async Task<Result<int>> DeleteCity(int Id)
        {
            try
            {

                var data = await _cityRepository.GetByIdAsync(Id);
                if (data == null)
                {
                    return await Result<int>.FailAsync("City not found");
                }
                ////var isUsed = await _partyLedgerRepository.AnyAsync(x => x.state_id == Id);

                //if (isUsed)
                //{
                //    return await Result<int>.FailAsync("Cannot delete. This State  is linked with Party Ledger Master.");
                //}
                await _cityRepository.DeleteAsync(data);
                return await Result<int>.SuccessAsync("City Deleted");
            }
            catch (Exception ex)
            {

                return await Result<int>.FailAsync($"Error while deleting Citys: {ex.Message}");
            }
        }

        public async Task<List<MenuMaster>> GetMenu()
        {


            var data = await _menuRepository.GetAllAsync();
            return data.ToList();


        }

        public async Task<Result<int>> InsertMenu(MenuMaster menuMaster)
        {
            try
            {
                await _menuRepository.AddAsync(menuMaster);
                return await Result<int>.SuccessAsync(menuMaster.Menu_Id, "Country Saved");
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<Result<int>> UpdateMenu(MenuMaster menuMaster)
        {
            await _menuRepository.UpdateAsync(menuMaster);
            return await Result<int>.SuccessAsync(menuMaster.Menu_Id, "Country Update");
        }

        public async Task<Result<int>> DeleteMenu(int Id)
        {
            try
            {

                var data = await _menuRepository.GetByIdAsync(Id);
                if (data == null)
                {
                    return await Result<int>.FailAsync("Country not found");
                }
                //var isUsed = await _stateRepository.AnyAsync(x => x.country_id == Id);

                //if (isUsed)
                //{
                //    return await Result<int>.FailAsync("Cannot delete. This Country  is linked with State Master.");
                //}
                await _menuRepository.DeleteAsync(data);
                return await Result<int>.SuccessAsync("Country Deleted");
            }
            catch (Exception ex)
            {

                return await Result<int>.FailAsync($"Error while deleting Country: {ex.Message}");
            }
        }

        public async Task<List<SubMenuMaster>> GetSubMenu()
        {
            try
            {

                var data = await _subMenuRepository.GetAllAsync();
                return data.ToList();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<Result<int>> InsertSubMenu(SubMenuMaster SubMenu)
        {
            await _subMenuRepository.AddAsync(SubMenu);
            return await Result<int>.SuccessAsync(SubMenu.SubMuenu_id, "SubMenu Saved");
        }

        public async Task<Result<int>> UpdateSubMenu(SubMenuMaster SubMenu)
        {
            await _subMenuRepository.UpdateAsync(SubMenu);
            return await Result<int>.SuccessAsync(SubMenu.SubMuenu_id, "SubMenu Update");
        }

        public async Task<Result<int>> DeleteSubMenu(int Id)
        {
            try
            {

                var data = await _subMenuRepository.GetByIdAsync(Id);
                if (data == null)
                {
                    return await Result<int>.FailAsync("SubMenu not found");
                }
                ////var isUsed = await _partyLedgerRepository.AnyAsync(x => x.state_id == Id);

                //if (isUsed)
                //{
                //    return await Result<int>.FailAsync("Cannot delete. This State  is linked with Party Ledger Master.");
                //}
                await _subMenuRepository.DeleteAsync(data);
                return await Result<int>.SuccessAsync("SubMenu Deleted");
            }
            catch (Exception ex)
            {

                return await Result<int>.FailAsync($"Error while deleting State: {ex.Message}");
            }
        }
    }
}
