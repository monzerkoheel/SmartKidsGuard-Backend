using SmartKidsGuard.Core.Contracts.ServicesContract;
using SmartKidsGuard.Core.Contracts.Specifications;
using SmartKidsGuard.Core.Contracts.UnitOfWorkContract;
using SmartKidsGuard.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartKidsGuard.Service.Services
{
    public class SafeZoneService : ISafeZoneService
    {
        private readonly IUnitOfWork _unitOfWork;

        public SafeZoneService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<SafeZone> CreateAsync(SafeZone zone)
        {
            if (zone.Type == SafeZoneType.Home || zone.Type == SafeZoneType.School)
            {
                var typeSpec = new BaseSpecification<SafeZone>(
                    z => z.ChildId == zone.ChildId && z.Type == zone.Type);

                var existingTypeZone = (await _unitOfWork.Repository<SafeZone>()
                    .ListAsync(typeSpec)).FirstOrDefault();

                if (existingTypeZone != null)
                {
                    throw new InvalidOperationException(
                        $"This child already has a {zone.Type} safe zone");
                }
            }

            var spec = new BaseSpecification<SafeZone>(z => z.ChildId == zone.ChildId);
            var existingZones = await _unitOfWork.Repository<SafeZone>().ListAsync(spec);

            foreach (var existingZone in existingZones)
            {
                var distance = CalculateDistance(zone.CenterLatitude,zone.CenterLongitude,existingZone.CenterLatitude,existingZone.CenterLongitude);

                if (distance < 400)
                {
                    throw new InvalidOperationException($"This safe zone overlaps with {existingZone.Name} zone");
                }
            }
            
            var result = await _unitOfWork.Repository<SafeZone>().AddAsync(zone);
            var check = await _unitOfWork.CompleteAsync();
            if (check == 0)
            {
                throw new Exception("Server Error");
            }
            return result;
        }

        public async Task<bool> UpdateNameAsync(int safeZoneId, string name)
        {
            var zone = await _unitOfWork.Repository<SafeZone>().GetByIdAsync(safeZoneId);

            if (zone == null)
                return false;

            zone.Name = name;

            _unitOfWork.Repository<SafeZone>().Update(zone);
            var result = await _unitOfWork.CompleteAsync();

            return result > 0;
        }

        public async Task<bool> DeleteAsync(int safeZoneId)
        {
            var zone = await _unitOfWork.Repository<SafeZone>().GetByIdAsync(safeZoneId);

            if (zone == null)
                return false;

            _unitOfWork.Repository<SafeZone>().Delete(zone);
            var result = await _unitOfWork.CompleteAsync();

            return result > 0;
        }

        public async Task<IReadOnlyList<SafeZone>> GetChildZonesAsync(int childId)
        {
            var spec = new BaseSpecification<SafeZone>(z => z.ChildId == childId);

            var zones = await _unitOfWork.Repository<SafeZone>().ListAsync(spec);

            return zones;
        }

        public async Task<SafeZone?> GetByIdAsync(int safeZoneId)
        {
            var result = await _unitOfWork.Repository<SafeZone>().GetByIdAsync(safeZoneId);
            if (result == null)
            {
                throw new KeyNotFoundException("Not found the Safe zone");
            }
            return result;
        }

        public async Task<bool> CheckSafeZoneAuthorizationAsync(int safeZoneId, string parentId)
        {
            var zone = await _unitOfWork.Repository<SafeZone>().GetByIdAsync(safeZoneId);

            if (zone == null)
                throw new KeyNotFoundException("Not Found the Safe zone");

            var childId = zone.ChildId;

            var relationSpec = new BaseSpecification<ParentChild>(x => x.ParentId == parentId && x.ChildId == childId);

            var relation = (await _unitOfWork.Repository<ParentChild>()
                .ListAsync(relationSpec)).FirstOrDefault();

            if (relation == null)
            {
                return false;
            }
            return true;
        }


        private double CalculateDistance(decimal lat1, decimal lon1,decimal lat2, decimal lon2)
        {
            const double R = 6371000; // Earth radius in meters

            double dLat = ToRadians((double)(lat2 - lat1));
            double dLon = ToRadians((double)(lon2 - lon1));

            double a =
                Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(ToRadians((double)lat1)) *
                Math.Cos(ToRadians((double)lat2)) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

            return R * c;
        }

        private double ToRadians(double deg)
        {
            return deg * (Math.PI / 180);
        }

        public async Task<bool> HaveHomeSafeZoneAsync(int childId)
        {
            var spec = new BaseSpecification<SafeZone>(sz => sz.ChildId == childId && sz.Type == SafeZoneType.Home);
            var result = (await _unitOfWork.Repository<SafeZone>().ListAsync(spec)).FirstOrDefault();
            if (result == null)
                return false;
            return true;
        }

        public async Task<bool> HaveSchoolSafeZoneAsync(int childId)
        {
            var spec = new BaseSpecification<SafeZone>(sz => sz.ChildId == childId && sz.Type == SafeZoneType.School);
            var result = (await _unitOfWork.Repository<SafeZone>().ListAsync(spec)).FirstOrDefault();
            if (result == null)
                return false;
            return true;
        }
    }
}
