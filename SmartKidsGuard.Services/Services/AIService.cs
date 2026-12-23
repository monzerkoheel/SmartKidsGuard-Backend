using SmartKidsGuard.Core.Contracts.ServicesContract;
using SmartKidsGuard.Core.Contracts.Specifications;
using SmartKidsGuard.Core.Contracts.UnitOfWorkContract;
using SmartKidsGuard.Core.Helper_Model;
using SmartKidsGuard.Core.Models;

namespace SmartKidsGuard.Service.Services
{
    public class AIService : IAIService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AIService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> ProcessAIResultAsync(AIResponseModel model)
        {
            EventType? modelType = null;

            if (model.Type == AIResponseType.Advice)
                modelType = EventType.AIAdvice;

            if (model.Type == AIResponseType.Warning)
                modelType = EventType.AIWarning;

            if (modelType is null)
                throw new InvalidDataException("Invalid AI response type");


            var statusSpec = new BaseSpecification<ChildStatus>(x =>x.ChildId == model.ChildId);
            var childStatuses = (await _unitOfWork.Repository<ChildStatus>().ListAsync(statusSpec)).FirstOrDefault();

            var checkTime = DateTime.UtcNow.AddMinutes(-30);
            if (childStatuses.AIState == AIState.Advice && childStatuses.AIStateTime.HasValue && childStatuses.AIStateTime.Value >= checkTime && model.Type == AIResponseType.Advice)
                return false;
            if (childStatuses.AIState == AIState.Warning && childStatuses.AIStateTime.HasValue && childStatuses.AIStateTime.Value >= checkTime && model.Type == AIResponseType.Warning)
                return false;
            var aiEvent = new ChildEvent
            {
                ChildId = model.ChildId,
                EventType = modelType.Value,
                Message = model.Message,
                CreatedAt = DateTime.UtcNow
            };
            if (model.Type == AIResponseType.Advice)
            {
                childStatuses.AIState = AIState.Advice;
                childStatuses.AIStateTime = DateTime.UtcNow;
            }
            if (model.Type == AIResponseType.Warning)
            {
                childStatuses.AIState = AIState.Warning;
                childStatuses.AIStateTime = DateTime.UtcNow;
            }
            await _unitOfWork.Repository<ChildEvent>().AddAsync(aiEvent);
            _unitOfWork.Repository<ChildStatus>().Update(childStatuses);
            var result = await _unitOfWork.CompleteAsync();


            return (result > 0);
        }
    }
}
