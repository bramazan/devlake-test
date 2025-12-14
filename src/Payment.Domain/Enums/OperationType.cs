namespace Payment.Domain.Enums;

public enum OperationType
{
    Sale,       // DB: SALE - Direkt satış
    PreAuth,    // DB: PRE_AUTH - Ön yetkilendirme
    PostAuth,   // DB: POST_AUTH - Son yetkilendirme (yakalama)
    Void,       // DB: VOID - İptal
    Refund      // DB: REFUND - İade
}
