using SmartKidsGuard.Core.Contracts.Specifications.Readers_Specifications;
using SmartKidsGuard.Core.Contracts.UnitOfWorkContract;
using SmartKidsGuard.Core.Models;
using SmartKidsGuard.Core.Service_Response_Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartKidsGuard.Core.Contracts.ServicesContract
{
    public interface IRFIDService
    {
        Task<OperationResultModel> AddSingleReaderAsync(RFIDReader Reader);
        Task<OperationResultModel> AddMultiReadersAsync(List<RFIDReader> Readers);
        Task<IReadOnlyList<RFIDReader>> GetReadersAsync(ReaderSpecParams readerSpec);
        Task<RFIDReader?> GetReaderAsync(int readerId);
        Task<IReadOnlyList<RFIDReader>?> SchoolPairAsync(int schoolId, int GateReadersCount, int BusReadersCount);
        Task<OperationResultModel> UnpairFromSchoolAsync(int readerId);
        Task<OperationResultModel> DeleteAsync(int readerId);
        Task<bool> ReceiveRFIDEventAsync(string deviceIdentifier, string readerIdentifier, RFIDEventTypes eventTypes);

        Task SaveFileAsync(SchoolReadersFile dto);
        Task<IReadOnlyList<SchoolReadersFile>> GetAllFilesAsync();
    }
}
