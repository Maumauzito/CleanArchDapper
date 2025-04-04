namespace CleanArchDapper.Domain.Query
{
    public static class DapperQuerys
    {
        public static readonly string ListAll = "select * from quotes";

        public static readonly string query = @"SELECT 
                                                  Id_sistema AS IdSistema,
                                                  nome_sistema AS NomeSistema,
                                                  codigo_sistema AS CodigoSistema,
                                                  plataforma_sistema AS PlataformaSistema,
                                                  Id_cobranca AS IdCobranca
                                             FROM dbo.sistema_db";
    }
}
