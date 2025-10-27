namespace CrudSqlServer.Models
{
    public class AuditLog
    {
        public int Id { get; set; }

        // Usuário logado que executou a ação
        public string UserName { get; set; } = string.Empty;

        // Ação registrada (CREATE / UPDATE / DELETE / GET)
        public string Action { get; set; } = string.Empty;

        // Id do produto (se aplicável)
        public int? ProductId { get; set; }

        // Data/hora UTC da operação
        public DateTime Timestamp { get; set; }

        // Campo opcional para detalhes adicionais
        public string? Details { get; set; }
    }
}

