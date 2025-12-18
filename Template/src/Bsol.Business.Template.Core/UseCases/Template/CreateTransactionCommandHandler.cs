using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ardalis.Result;
using Ardalis.SharedKernel;
using Bsol.Business.Template.Core.Interfaces.Services;
using Bsol.Business.Template.Core.TemplateAggregate.Specifications;
using Bsol.Business.Template.SharedKernel.Interfaces;


namespace Bsol.Business.Template.Core.UseCases.Template;

public class CreateTransactionCommandHandler(SharedKernel.Interfaces.IRepository<TemplateAggregate.Template> _repository) : ICommandHandler<CreateTemplateCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(CreateTransactionCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var destination = request.DestinationAccountId;
            var source = request.SourceAccountId;
            var amunt = request.amount;
            if (amunt < 0)
            {
                return Result.Error("No se puede enviar poner valores negativos");
            } 

            if ( destination  == null )
            {
                return Result.Error("No se encontro la cuenta destino");
            }

            if (source == null)
            {
                return Result.Error("No se encontro la cuenta origen");
            }
            if (destination == source)
            {
                return Result<Guid>.Error("No´púede enviar a al misma cuenta");
            }
            

            return ;
        }
        catch (Exception ex)
        {

            return Result.Error(ex.Message);
        }
    }
}
