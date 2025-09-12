using Applications.DTOs;
using Applications.Interfaces;
using AutoMapper;
using Common.Helpers;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using System.Linq.Expressions;

namespace Applications.Services
{
    public class ChainOfCustodyService : IChainOfCustodyService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IAuditLogService _auditLogService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ChainOfCustodyService(IUnitOfWork unitOfWork, IMapper mapper, IAuditLogService auditLogService, IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _auditLogService = auditLogService;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<ChainOfCustodyDto> Save(ChainOfCustodyDto dto)
        {
            dto.Client = null;

            var chainOfCustody = _mapper.Map<ChainOfCustody>(dto);
            chainOfCustody.Client = null;
            chainOfCustody.CreatedBy = int.Parse(_httpContextAccessor.HttpContext?.User.GetUserId() ?? "0");
            chainOfCustody.CreatedDate = DateTime.UtcNow;

            // Generate QR codes for all samples
            foreach (var sample in chainOfCustody.Samples)
            {
                sample.QRCode = QRCodeHelper.GenerateQRCodeBase64(sample.SampleId.ToString());
            }

            _unitOfWork.ChainOfCustody.Add(chainOfCustody);
            await _unitOfWork.Save();

            await _auditLogService.SaveLog(new LogDto
            {
                Action = "Chain Of Custody Save",
                Remarks = $"Chain Of Custody has been created."
            });

            return _mapper.Map<ChainOfCustodyDto>(chainOfCustody);
        }

        public async Task<ChainOfCustodyDto> Update(ChainOfCustodyDto dto)
        {
            dto.Client = null;

            var chainOfCustody = _mapper.Map<ChainOfCustody>(dto);

            chainOfCustody.ModifiedBy = int.Parse(_httpContextAccessor.HttpContext?.User.GetUserId() ?? "0");
            chainOfCustody.ModifiedDate = DateTime.UtcNow;
            chainOfCustody.Client = null;

            foreach (var sample in chainOfCustody.Samples)
            {
                if (sample.SampleId == Guid.Empty)
                    sample.SampleId = Guid.NewGuid();

                if (string.IsNullOrEmpty(sample.QRCode))
                    sample.QRCode = QRCodeHelper.GenerateQRCodeBase64(sample.SampleId.ToString());
            }

            chainOfCustody = await _unitOfWork.ChainOfCustody.UpdateCOC(chainOfCustody);
            await _unitOfWork.Save();
            
            await _auditLogService.SaveLog(new LogDto
            {
                Action = "Chain Of Custody Update",
                Remarks = $"Chain Of Custody has been updated."
            });

            return _mapper.Map<ChainOfCustodyDto>(chainOfCustody);
        }

        public async Task<bool> Delete(int id)
        {
            var chainOfCustody = await _unitOfWork.ChainOfCustody.Get(c => c.COCId == id);

            if (chainOfCustody == null)
            {
                return false;
            }

            chainOfCustody.ModifiedBy = int.Parse(_httpContextAccessor.HttpContext?.User.GetUserId() ?? "0");
            chainOfCustody.ModifiedDate = DateTime.UtcNow;

            _unitOfWork.ChainOfCustody.SoftRemove(chainOfCustody);

            await _unitOfWork.Save();

            await _auditLogService.SaveLog(new LogDto
            {
                Action = "Chain Of Custody Delete",
                Remarks = $"Chain of Custody has been deleted."
            });

            return true;
        }

        public async Task<ChainOfCustodyDto?> Get(Expression<Func<ChainOfCustody, bool>> filter)
        {
            var chainOfCustody = await _unitOfWork.ChainOfCustody.GetChainOfCustody(filter);

            if (chainOfCustody==null)
            {
                return null;
            }

            chainOfCustody.Samples = chainOfCustody.Samples.OrderBy(s => s.SampledDate).ThenBy(s => s.Product.ProductName).ToList();
            return _mapper.Map<ChainOfCustodyDto>(chainOfCustody);
        }

        public async Task<IEnumerable<ChainOfCustodyDto>?> GetAll(Expression<Func<ChainOfCustody, bool>>? filter = null)
        {
            var chainOfCustodies = await _unitOfWork.ChainOfCustody.GetChainOfCustodies(filter);

            if (chainOfCustodies == null || !chainOfCustodies.Any())
            {
                return null;
            }

            return _mapper.Map<IEnumerable<ChainOfCustodyDto>>(chainOfCustodies);
        }
    }
}
