using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ardalis.GuardClauses;
using Bsol.Business.Template.SharedKernel.Audit;
using Bsol.Business.Template.SharedKernel.Interfaces;

namespace Bsol.Business.Template.Core.TemplateAggregate;

public class Transaction(string sourceAccountId, string destinationAccountId, decimal amount)
{
    public string SourceAccountId { get; set; } = Guard.Against.NullOrEmpty(sourceAccountId);
    public string DestinationAccountId { get; set; } = Guard.Against.NullOrEmpty(destinationAccountId);
    public decimal Amount { get; set; } = Guard.Against.NullOrEmpty<decimal>(amount);

    public Transaction(Guid id, string sourceAccountId, string destinationAccountId, decimal amount) : this(sourceAccountId, destinationAccountId, amount)
    {
        SourceAccountId = sourceAccountId;
        DestinationAccountId = destinationAccountId;
        Amount = amount;
    }
}
