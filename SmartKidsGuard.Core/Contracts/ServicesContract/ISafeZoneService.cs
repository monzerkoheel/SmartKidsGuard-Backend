using SmartKidsGuard.Core.Contracts.Specifications;
using SmartKidsGuard.Core.Contracts.UnitOfWorkContract;
using SmartKidsGuard.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartKidsGuard.Core.Contracts.ServicesContract
{
    public interface ISafeZoneService
    {
        Task<SafeZone> CreateAsync(SafeZone dto);

        Task<bool> UpdateNameAsync(int safeZoneId, string name);

        Task<bool> DeleteAsync(int safeZoneId);

        Task<IReadOnlyList<SafeZone>> GetChildZonesAsync(int childId);

        Task<SafeZone?> GetByIdAsync(int safeZoneId);

        Task<bool> HaveHomeSafeZoneAsync(int childId);
        Task<bool> HaveSchoolSafeZoneAsync(int childId);

        Task<bool> CheckSafeZoneAuthorizationAsync(int safeZoneId, string parentId);
    }
}
