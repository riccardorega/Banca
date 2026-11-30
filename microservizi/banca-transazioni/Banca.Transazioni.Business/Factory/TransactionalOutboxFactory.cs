using Banca.Transazioni.Repository.Model;
using Banca.Transazioni.Shared;
using System.Text.Json;
using Utility.Kafka.Constants;
using Utility.Kafka.Messages;

namespace Banca.Transazioni.Business.Factory;

public static class TransactionalOutboxFactory
{
    #region Bonifici

    public static TransactionalOutbox CreateInsert(BonificoDto dto) => Create(dto, Operations.Insert);

    private static TransactionalOutbox Create(BonificoDto dto, string operation) => Create(nameof(Bonifico), dto, operation);

    #endregion

    private static TransactionalOutbox Create<TDTO>(string table, TDTO dto, string operation) where TDTO : class, new()
    {
        OperationMessage<TDTO> opMsg = new OperationMessage<TDTO>() {
            Dto = dto,
            Operation = operation
        };
        opMsg.CheckMessage();

        return new TransactionalOutbox(){
            Tabella = table,
            Messaggio = JsonSerializer.Serialize(opMsg)
        };
    }
}
