using EventManagement.Domain.Entities;

namespace EventManagement.Console;

class Program
{
    static void Main(string[] args)
    {
        System.Console.WriteLine("╔═══════════════════════════════════════════════════════════════════╗");
        System.Console.WriteLine("║    SISTEMA DE GERENCIAMENTO DE EVENTOS - Demonstração Prática    ║");
        System.Console.WriteLine("╚═══════════════════════════════════════════════════════════════════╝");
        System.Console.WriteLine();

        #region 1. Speaker Examples
        System.Console.WriteLine("═══════════════════════════════════════════════════════════════════");
        System.Console.WriteLine("  REGIÃO 1: Exemplos de Speaker (Palestrante)");
        System.Console.WriteLine("═══════════════════════════════════════════════════════════════════");
        System.Console.WriteLine();

        // Criar palestrantes válidos
        System.Console.WriteLine("✓ Criando palestrantes válidos:");
        var speaker1 = new Speaker(1, "João Silva", "joao.silva@email.com");
        speaker1.SetBiography("Especialista em C# com 10 anos de experiência em desenvolvimento de sistemas empresariais.");
        speaker1.Company = "Tech Corp";
        speaker1.LinkedInProfile = "https://linkedin.com/in/joaosilva";
        System.Console.WriteLine($"  {speaker1}");
        System.Console.WriteLine($"  Biografia: {speaker1.Biography}");
        System.Console.WriteLine($"  LinkedIn: {speaker1.LinkedInProfile}");
        System.Console.WriteLine();

        var speaker2 = new Speaker(2, "Maria Santos", "maria.santos@email.com");
        speaker2.SetBiography("Arquiteta de software e MVP Microsoft");
        System.Console.WriteLine($"  {speaker2}");
        System.Console.WriteLine($"  Biografia: {speaker2.Biography}");
        System.Console.WriteLine();

        // Tentar criar com dados inválidos
        System.Console.WriteLine("✗ Tentando criar palestrantes com dados inválidos:");
        
        try
        {
            var invalidSpeaker = new Speaker(-1, "Teste", "teste@email.com");
        }
        catch (ArgumentOutOfRangeException ex)
        {
            System.Console.WriteLine($"  [ERRO] SpeakerId inválido: {ex.Message}");
        }

        try
        {
            var invalidSpeaker = new Speaker(1, "", "teste@email.com");
        }
        catch (ArgumentException ex)
        {
            System.Console.WriteLine($"  [ERRO] FullName vazio: {ex.Message}");
        }

        try
        {
            var invalidSpeaker = new Speaker(1, "Teste", "invalidemail");
        }
        catch (ArgumentException ex)
        {
            System.Console.WriteLine($"  [ERRO] Email sem '@': {ex.Message}");
        }
        System.Console.WriteLine();

        // Demonstrar SetBiography com diferentes valores
        System.Console.WriteLine("✓ Testando SetBiography com diferentes valores:");
        var speaker3 = new Speaker(3, "Carlos Oliveira", "carlos@email.com");
        
        speaker3.SetBiography("Biografia inicial");
        System.Console.WriteLine($"  Biografia válida: '{speaker3.Biography}'");
        
        speaker3.SetBiography(null);
        System.Console.WriteLine($"  Após SetBiography(null): {(speaker3.Biography == null ? "null" : speaker3.Biography)}");
        
        speaker3.SetBiography("   ");
        System.Console.WriteLine($"  Após SetBiography(\"   \"): {(speaker3.Biography == null ? "null" : speaker3.Biography)}");
        System.Console.WriteLine();

        // Mostrar Company e LinkedInProfile com null
        System.Console.WriteLine("✓ Testando Company e LinkedInProfile com [AllowNull]:");
        var speaker4 = new Speaker(4, "Ana Costa", "ana@email.com");
        speaker4.Company = null;
        speaker4.LinkedInProfile = null;
        System.Console.WriteLine($"  Company após null: '{speaker4.Company}' (retorna string vazia)");
        System.Console.WriteLine($"  LinkedInProfile após null: '{speaker4.LinkedInProfile}' (retorna string vazia)");
        System.Console.WriteLine();

        #endregion

        #region 2. Venue Examples
        System.Console.WriteLine("═══════════════════════════════════════════════════════════════════");
        System.Console.WriteLine("  REGIÃO 2: Exemplos de Venue (Local do Evento)");
        System.Console.WriteLine("═══════════════════════════════════════════════════════════════════");
        System.Console.WriteLine();

        // Criar locais válidos
        System.Console.WriteLine("✓ Criando locais válidos:");
        var venue1 = new Venue(1, "Centro de Convenções São Paulo", "Av. Paulista, 1000", 1500);
        venue1.SetDescription("Moderno centro de convenções com infraestrutura completa e tecnologia de ponta.");
        venue1.ParkingInfo = "Estacionamento gratuito para 500 veículos";
        System.Console.WriteLine($"  {venue1}");
        System.Console.WriteLine($"  Descrição: {venue1.Description}");
        System.Console.WriteLine($"  Estacionamento: {venue1.ParkingInfo}");
        System.Console.WriteLine();

        var venue2 = new Venue(2, "Auditório Tech Hub", "Rua da Inovação, 200", 300);
        System.Console.WriteLine($"  {venue2}");
        System.Console.WriteLine();

        // Demonstrar Venue.Default
        System.Console.WriteLine("✓ Demonstrando Venue.Default (local online):");
        var defaultVenue = Venue.Default;
        System.Console.WriteLine($"  {defaultVenue}");
        System.Console.WriteLine($"  Acessando Default novamente: {Venue.Default == defaultVenue} (mesma instância)");
        System.Console.WriteLine();

        // Mostrar SetDescription
        System.Console.WriteLine("✓ Testando SetDescription:");
        var venue3 = new Venue(3, "Espaço Cultural", "Centro, 500", 200);
        venue3.SetDescription("Local histórico renovado");
        System.Console.WriteLine($"  Descrição válida: '{venue3.Description}'");
        
        venue3.SetDescription(null);
        System.Console.WriteLine($"  Após SetDescription(null): {(venue3.Description == null ? "null" : venue3.Description)}");
        System.Console.WriteLine();

        // Demonstrar ParkingInfo com null
        System.Console.WriteLine("✓ Testando ParkingInfo com [AllowNull]:");
        venue3.ParkingInfo = null;
        System.Console.WriteLine($"  ParkingInfo após null: '{venue3.ParkingInfo}' (retorna string vazia)");
        System.Console.WriteLine();

        #endregion

        #region 3. Event Examples
        System.Console.WriteLine("═══════════════════════════════════════════════════════════════════");
        System.Console.WriteLine("  REGIÃO 3: Exemplos de Event (Evento)");
        System.Console.WriteLine("═══════════════════════════════════════════════════════════════════");
        System.Console.WriteLine();

        // Criar eventos válidos
        System.Console.WriteLine("✓ Criando eventos válidos:");
        var evento1 = new Event(1, ".NET Conference 2025", new DateTime(2025, 12, 15, 9, 0, 0), TimeSpan.FromHours(8));
        System.Console.WriteLine($"  {evento1}");
        System.Console.WriteLine();

        // Mostrar lazy loading de Venue
        System.Console.WriteLine("✓ Demonstrando lazy loading do Venue:");
        System.Console.WriteLine($"  Venue antes de definir: {evento1.Venue.Name} (carregou Default automaticamente)");
        
        var evento2 = new Event(2, "Workshop C# Avançado", new DateTime(2025, 11, 20, 14, 0, 0), TimeSpan.FromHours(4));
        evento2.Venue = venue1;
        System.Console.WriteLine($"  Evento 2 com Venue customizado: {evento2.Venue.Name}");
        System.Console.WriteLine();

        // Demonstrar SetEventCode e [DisallowNull]
        System.Console.WriteLine("✓ Testando SetEventCode com [DisallowNull]:");
        System.Console.WriteLine($"  EventCode inicial: '{evento1.EventCode}' (string vazia, nunca null)");
        
        evento1.SetEventCode("  NETCONF2025  ");
        System.Console.WriteLine($"  Após SetEventCode com espaços: '{evento1.EventCode}' (trimmed)");
        
        try
        {
            evento1.SetEventCode(null!);
        }
        catch (ArgumentNullException ex)
        {
            System.Console.WriteLine($"  [ERRO] Tentativa de SetEventCode(null): {ex.Message}");
        }
        System.Console.WriteLine();

        // Atribuir palestrante principal
        System.Console.WriteLine("✓ Atribuindo palestrante principal:");
        System.Console.WriteLine($"  MainSpeaker antes: {(evento1.MainSpeaker == null ? "null (opcional)" : evento1.MainSpeaker.FullName)}");
        
        evento1.AssignMainSpeaker(speaker1);
        System.Console.WriteLine($"  MainSpeaker depois: {evento1.MainSpeaker.FullName}");
        System.Console.WriteLine();

        // Mostrar Requirements e Notes com [AllowNull]
        System.Console.WriteLine("✓ Testando Requirements e Notes com [AllowNull]:");
        evento1.Requirements = null;
        evento1.Notes = null;
        System.Console.WriteLine($"  Requirements após null: '{evento1.Requirements}' (retorna string vazia)");
        System.Console.WriteLine($"  Notes após null: '{evento1.Notes}' (retorna string vazia)");
        
        evento1.Requirements = "Conhecimento básico em C# e .NET";
        evento1.Notes = "Trazer notebook. Coffee break incluso.";
        System.Console.WriteLine($"  Requirements definido: '{evento1.Requirements}'");
        System.Console.WriteLine($"  Notes definido: '{evento1.Notes}'");
        System.Console.WriteLine();

        #endregion

        #region 4. Complete Scenario
        System.Console.WriteLine("═══════════════════════════════════════════════════════════════════");
        System.Console.WriteLine("  REGIÃO 4: Cenário Completo - Evento Configurado");
        System.Console.WriteLine("═══════════════════════════════════════════════════════════════════");
        System.Console.WriteLine();

        // Criar palestrante
        var speaker = new Speaker(10, "João Silva", "joao@email.com");
        speaker.SetBiography("Especialista em C# com 10 anos de experiência");
        speaker.Company = "Tech Corp";
        System.Console.WriteLine("✓ Palestrante criado:");
        System.Console.WriteLine($"  {speaker}");
        System.Console.WriteLine($"  Biografia: {speaker.Biography}");
        System.Console.WriteLine();

        // Criar local
        var venue = new Venue(10, "Centro de Convenções", "Av. Principal, 100", 500);
        venue.SetDescription("Moderno centro com infraestrutura completa");
        venue.ParkingInfo = "200 vagas gratuitas";
        System.Console.WriteLine("✓ Local criado:");
        System.Console.WriteLine($"  {venue}");
        System.Console.WriteLine($"  Descrição: {venue.Description}");
        System.Console.WriteLine();

        // Criar evento
        var evento = new Event(10, ".NET Conference 2025", new DateTime(2025, 12, 15, 9, 0, 0), TimeSpan.FromHours(8));
        evento.SetEventCode("NETCONF2025");
        evento.SetDescription("Conferência anual sobre tecnologias .NET");
        evento.Venue = venue;
        evento.AssignMainSpeaker(speaker);
        evento.Requirements = "Conhecimento em C#";
        evento.Notes = "Certificado incluso";

        System.Console.WriteLine("✓ Evento completo configurado:");
        System.Console.WriteLine($"\n{evento}");
        System.Console.WriteLine($"  Código: {evento.EventCode}");
        System.Console.WriteLine($"  Descrição: {evento.Description}");
        System.Console.WriteLine($"  Local: {evento.Venue}");
        System.Console.WriteLine($"  Palestrante: {evento.MainSpeaker?.FullName ?? "A definir"}");
        System.Console.WriteLine($"  Requisitos: {evento.Requirements}");
        System.Console.WriteLine($"  Observações: {evento.Notes}");
        System.Console.WriteLine();

        #endregion

        System.Console.WriteLine("═══════════════════════════════════════════════════════════════════");
        System.Console.WriteLine("  Demonstração concluída com sucesso!");
        System.Console.WriteLine("  Todos os conceitos de null safety e programação defensiva aplicados.");
        System.Console.WriteLine("═══════════════════════════════════════════════════════════════════");
    }
}
