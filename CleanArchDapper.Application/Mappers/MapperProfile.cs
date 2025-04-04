using AutoMapper;
using CleanArchDapper.Application.Dtos;
using CleanArchDapper.Domain.Entities;

namespace CleanArchDapper.Application.Mappers
{
    public class MapperProfile : Profile
    {
        public MapperProfile()
        {
            //CreateMap<Account, AccountDTO>();

            //CreateMap<TransactionDTO, Transaction>()
            //        .AfterMap((src, target) =>
            //        {
            //            target.CorrelationId = Guid.NewGuid();
            //            target.CreatedAt = DateTime.Now;
            //        });

            CreateMap<SistemaDTO, Product>()
                .AfterMap((src, dst) =>
                {
                    dst.Name = src.NomeSistema;
                });
        }
    }
}
