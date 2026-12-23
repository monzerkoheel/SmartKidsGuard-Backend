using Microsoft.EntityFrameworkCore;
using SmartKidsGuard.Core.Contracts.ServicesContract;
using SmartKidsGuard.Core.Contracts.Specifications;
using SmartKidsGuard.Core.Contracts.Specifications.Readers_Specifications;
using SmartKidsGuard.Core.Contracts.UnitOfWorkContract;
using SmartKidsGuard.Core.Models;
using SmartKidsGuard.Core.Service_Response_Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartKidsGuard.Service.Services
{
    public class RFIDService : IRFIDService
    {
        private readonly IUnitOfWork _unitOfWork;

        public RFIDService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<OperationResultModel> AddSingleReaderAsync(RFIDReader Reader)
        {
            var spec = new BaseSpecification<RFIDReader>(r => (r.SerialNumber == Reader.SerialNumber) || (r.ReaderIdentifier == Reader.ReaderIdentifier));
            var checkReder = (await _unitOfWork.Repository<RFIDReader>().ListAsync(spec)).FirstOrDefault();
            if (checkReder != null)
            {
                throw new InvalidOperationException("Invalid data");
            }
            await _unitOfWork.Repository<RFIDReader>().AddAsync(Reader);
            var result = await _unitOfWork.CompleteAsync();
            if (result == 0)
            {
                throw new Exception("Server Error");
            }
            return new OperationResultModel
            {
                IsSuccess = true,
                Message = "RFID Reader has been added successfully."
            };
        }

        public async Task<OperationResultModel> AddMultiReadersAsync(List<RFIDReader> Readers)
        {
            var serials = Readers.Select(r => r.SerialNumber).ToList();
            var identifiers = Readers.Select(r => r.ReaderIdentifier).ToList();

            var serialsSpec = new BaseSpecification<RFIDReader>(r => serials.Contains(r.SerialNumber));
            var existingSerials = (await _unitOfWork.Repository<RFIDReader>().ListAsync(serialsSpec))
                                    .Select(r => r.SerialNumber)
                                    .ToList();

            var identifiersSpec = new BaseSpecification<RFIDReader>(r => identifiers.Contains(r.ReaderIdentifier));
            var existingIdentifiers = (await _unitOfWork.Repository<RFIDReader>().ListAsync(identifiersSpec))
                                    .Select(r => r.ReaderIdentifier)
                                    .ToList();

            var newReaders = new List<RFIDReader>();
            var usedSerials = new HashSet<string>();
            var usedIdentifiers = new HashSet<string>();

            foreach (var reader in Readers)
            {
                if (!usedSerials.Add(reader.SerialNumber) ||
                    !usedIdentifiers.Add(reader.ReaderIdentifier))
                    continue;
                if (existingSerials.Contains(reader.SerialNumber) ||
                    existingIdentifiers.Contains(reader.ReaderIdentifier))
                    continue;
                newReaders.Add(reader);
            }

            if (newReaders.Count > 0)
            {
                await _unitOfWork.Repository<RFIDReader>().AddRangeAsync(newReaders);
            }
            var result = await _unitOfWork.CompleteAsync();
            if (result == 0)
            {
                throw new Exception("Server Error");
            }
            return new OperationResultModel
            {
                IsSuccess = true,
                Message = $"{newReaders.Count} readers have been added successfully."
            };
        }

        public async Task<IReadOnlyList<RFIDReader>> GetReadersAsync(ReaderSpecParams readerSpec)
        {
            var spec = new ReaderSpecification(readerSpec);
            var readers = await _unitOfWork.Repository<RFIDReader>().ListAsync(spec);
            return readers;
        }

        public async Task<RFIDReader?> GetReaderAsync(int readerId)
        {
            var reader = await _unitOfWork.Repository<RFIDReader>().GetByIdAsync(readerId);
            if (reader == null)
            {
                throw new KeyNotFoundException("Reader is not found");
            }
            return reader;
        }

        public async Task<IReadOnlyList<RFIDReader>?> SchoolPairAsync(int schoolId, int GateReadersCount ,int BusReadersCount)
        {
            var count = GateReadersCount + BusReadersCount;
            var spec = new BaseSpecification<RFIDReader>(r => r.SchoolId == null && r.RFIDReaderLocationType == null);
            var readers = await _unitOfWork.Repository<RFIDReader>().ListAsync(spec);

            if (readers.Count < count)
            {
                throw new Exception("There aren't enough readers.");
            }

            var schoolReaders = new List<RFIDReader>();

            for (int i = 0; i < GateReadersCount; i++)
            {
                readers[i].SchoolId = schoolId;
                readers[i].RFIDReaderLocationType = RFIDReaderLocationTypes.Gate;
                _unitOfWork.Repository<RFIDReader>().Update(readers[i]);
                schoolReaders.Add(readers[i]);
            }

            IReadOnlyList<RFIDReader> busReaders = readers.Skip(GateReadersCount).ToList();

            for (int i = 0; i < BusReadersCount; i++)
            {
                busReaders[i].SchoolId = schoolId;
                busReaders[i].RFIDReaderLocationType = RFIDReaderLocationTypes.Bus;
                _unitOfWork.Repository<RFIDReader>().Update(busReaders[i]);
                schoolReaders.Add(busReaders[i]);
            }

            var result = await _unitOfWork.CompleteAsync();
            if (result == 0)
            {
                throw new Exception("Server Error");
            }
            return schoolReaders;
        }

        public async Task<OperationResultModel> UnpairFromSchoolAsync(int readerId)
        {
            var reader = await _unitOfWork.Repository<RFIDReader>().GetByIdAsync(readerId);

            if (reader == null)
                throw new KeyNotFoundException("Reader not found");

            reader.SchoolId = null;
            reader.RFIDReaderLocationType = null;
            _unitOfWork.Repository<RFIDReader>().Update(reader);

            var result = await _unitOfWork.CompleteAsync();

            if (result == 0)
            {
                throw new Exception("Server Error");
            }

            return new OperationResultModel
            {
                IsSuccess = true,
                Message = "Reader successfully unpaired from school."
            };
        }

        public async Task<OperationResultModel> DeleteAsync(int readerId)
        {
            var reader = await _unitOfWork.Repository<RFIDReader>().GetByIdAsync(readerId);

            if (reader == null)
                throw new KeyNotFoundException("Reader not found");

            if (reader.SchoolId is not null)
            {
                throw new InvalidDataException("You must Unpair School first");
            }

            _unitOfWork.Repository<RFIDReader>().Delete(reader);
            var result = await _unitOfWork.CompleteAsync();
            if (result == 0)
            {
                throw new Exception("Server Error");
            }
            return new OperationResultModel
            {
                IsSuccess = true,
                Message = "Reader has been deleted"
            };
        }

        public async Task<bool> ReceiveRFIDEventAsync(string deviceIdentifier, string readerIdentifier, RFIDEventTypes eventTypes)
        {
            var deviceSpec = new BaseSpecification<Device>(d => d.DeviceIdentifier == deviceIdentifier);
            var device = (await _unitOfWork.Repository<Device>().ListAsync(deviceSpec)).FirstOrDefault();

            var readerSpec = new BaseSpecification<RFIDReader>(r => r.ReaderIdentifier == readerIdentifier);
            var reader = (await _unitOfWork.Repository<RFIDReader>().ListAsync(readerSpec)).FirstOrDefault();

            if (device == null || reader == null || device.SchoolId != reader.SchoolId || device.Status != DeviceState.Active)
                throw new InvalidDataException();

            if (device.ChildId == null)
                throw new InvalidDataException("Device not linked to child");

            var childId = device.ChildId.Value;

            var statusSpec = new BaseSpecification<ChildStatus>(s => s.ChildId == childId);
            var childStatus = (await _unitOfWork.Repository<ChildStatus>().ListAsync(statusSpec)).FirstOrDefault();

            if (childStatus == null)
            {
                childStatus = new ChildStatus { ChildId = childId };
                await _unitOfWork.Repository<ChildStatus>().AddAsync(childStatus);
            }


            EventType? eventType = null;

            if (reader.RFIDReaderLocationType == RFIDReaderLocationTypes.Bus)
            {
                if (eventTypes == RFIDEventTypes.CheckIn && childStatus.RFIDState != RFIDState.InBus)
                {
                    eventType = EventType.EnteredBus;
                    childStatus.RFIDState = RFIDState.InBus;
                }
                else if (eventTypes == RFIDEventTypes.CheckOut && childStatus.RFIDState == RFIDState.InBus)
                {
                    eventType = EventType.ExitedBus;
                    childStatus.RFIDState = RFIDState.None;
                }
            }

            else if (reader.RFIDReaderLocationType == RFIDReaderLocationTypes.Gate)
            {
                if (eventTypes == RFIDEventTypes.CheckIn && childStatus.RFIDState != RFIDState.InSchool)
                {
                    eventType = EventType.EnteredSchool;
                    childStatus.RFIDState = RFIDState.InSchool;
                }
                else if (eventTypes == RFIDEventTypes.CheckOut && childStatus.RFIDState == RFIDState.InSchool)
                {
                    eventType = EventType.ExitedSchool;
                    childStatus.RFIDState = RFIDState.None;
                }
            }

            if (eventType == null)
                return false;

            var rfidRawEvent = new RFIDEvent
            {
                EventTypes = eventTypes,
                Timestamp = DateTime.UtcNow,
                DeviceId = device.Id,
                ReaderId = reader.Id
            };

            await _unitOfWork.Repository<RFIDEvent>().AddAsync(rfidRawEvent);

            var systemEvent = new ChildEvent
            {
                ChildId = childId,
                EventType = eventType.Value,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Repository<ChildEvent>().AddAsync(systemEvent);

            childStatus.RFIDStateTime = DateTime.UtcNow;
            _unitOfWork.Repository<ChildStatus>().Update(childStatus);

            var result = await _unitOfWork.CompleteAsync();

            return result > 0;
        }
        public async Task SaveFileAsync(SchoolReadersFile dto)
        {
            var file = new SchoolReadersFile
            {
                FileName = dto.FileName,
                FilePath = dto.FilePath,
                SchoolId = dto.SchoolId,
            };

            await _unitOfWork.Repository<SchoolReadersFile>().AddAsync(file);
            await _unitOfWork.CompleteAsync();
        }
        public async Task<IReadOnlyList<SchoolReadersFile>> GetAllFilesAsync()
        {
            return await _unitOfWork.Repository<SchoolReadersFile>().GetAllAsync();
        }
    }
}
