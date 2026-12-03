using TudoInclusoApi.Common;
using TudoInclusoApi.Models;
using TudoInclusoApi.Models.Enums;
using TudoInclusoApi.Services;

namespace TudoInclusoApi.Data;

public static class DbSeeder
{
    public static void Initialize(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.Database.EnsureCreated();
        if (!db.Users.Any()) Seed(db);
    }

    private static string Photo(string id) => $"https://images.unsplash.com/photo-{id}?auto=format&fit=crop&w=1200&q=80";

    private static void Seed(AppDbContext db)
    {
        var now = DateTime.UtcNow;
        var admin = NewUser("Equipe Tudo Incluso", "admin@tudoincluso.dev", "Admin@123", Role.Admin, now.AddDays(-90));
        var demo = NewUser("Ana Ribeiro", "cliente@tudoincluso.dev", "Cliente@123", Role.Customer, now.AddDays(-45));
        demo.Phone = "(63) 98765-4321";
        demo.ZipCode = "77001000";
        demo.Address = "Quadra 104 Norte, Avenida LO 2, 15";
        demo.City = "Palmas";
        demo.State = "TO";
        var customers = new List<User> { demo };
        string[] names = ["Mariana Costa", "Rafael Lima", "Juliana Alves", "Pedro Souza", "Beatriz Rocha", "Lucas Martins"];
        for (var i = 0; i < names.Length; i++)
        {
            var email = SlugGenerator.Create(names[i]).Replace('-', '.') + "@exemplo.com";
            customers.Add(NewUser(names[i], email, "Cliente@123", Role.Customer, now.AddDays(-60 + i * 7)));
        }
        db.Users.Add(admin);
        db.Users.AddRange(customers);

        var categories = new Dictionary<string, Category>
        {
            ["notebooks"] = new() { Name = "Notebooks", Type = ItemType.Product, Icon = "laptop" },
            ["computadores"] = new() { Name = "Computadores", Type = ItemType.Product, Icon = "pc-case" },
            ["componentes"] = new() { Name = "Componentes", Type = ItemType.Product, Icon = "cpu" },
            ["perifericos"] = new() { Name = "Periféricos", Type = ItemType.Product, Icon = "mouse" },
            ["redes"] = new() { Name = "Redes e Wi-Fi", Type = ItemType.Product, Icon = "router" },
            ["softwares"] = new() { Name = "Softwares", Type = ItemType.Product, Icon = "app-window" },
            ["impressoras"] = new() { Name = "Impressoras", Type = ItemType.Product, Icon = "printer" },
            ["assistencia-tecnica"] = new() { Name = "Assistência técnica", Type = ItemType.Service, Icon = "wrench" },
            ["redes-e-cabeamento"] = new() { Name = "Redes e cabeamento", Type = ItemType.Service, Icon = "network" },
            ["seguranca"] = new() { Name = "Segurança", Type = ItemType.Service, Icon = "shield-check" },
            ["consultoria-em-ti"] = new() { Name = "Consultoria em TI", Type = ItemType.Service, Icon = "briefcase" },
            ["suporte-remoto"] = new() { Name = "Suporte remoto", Type = ItemType.Service, Icon = "headset" },
            ["hospedagem-de-sites"] = new() { Name = "Hospedagem de sites", Type = ItemType.Service, Icon = "cloud" },
            ["notebooks-locacao"] = new() { Name = "Notebooks", Type = ItemType.Rental, Icon = "laptop" },
            ["projetores"] = new() { Name = "Projetores", Type = ItemType.Rental, Icon = "projector" },
            ["servidores"] = new() { Name = "Servidores", Type = ItemType.Rental, Icon = "server" },
            ["roteadores"] = new() { Name = "Roteadores", Type = ItemType.Rental, Icon = "router" }
        };
        foreach (var (slug, category) in categories) category.Slug = slug;
        db.Categories.AddRange(categories.Values);

        var day = 0;
        Item New(string category, string name, string shortDescription, string description, string specs, decimal price, decimal? oldPrice, int stock, bool featured, string photo) => new()
        {
            Category = categories[category],
            Type = categories[category].Type,
            Name = name,
            Slug = SlugGenerator.Create(name),
            ShortDescription = shortDescription,
            Description = description,
            Specs = specs,
            Price = price,
            OldPrice = oldPrice,
            Stock = stock,
            Featured = featured,
            ImageUrl = photo.StartsWith('/') ? photo : Photo(photo),
            CreatedAt = now.AddDays(-30 + day++)
        };

        var items = new List<Item>
        {
            New("notebooks", "Notebook UltraBook Pro 14", "Intel Core i7, 16 GB de RAM, SSD de 512 GB e tela OLED 2.8K.",
                "Leve, silencioso e com bateria para o dia inteiro. A tela OLED de 14 polegadas tem cores fiéis para quem trabalha com design, e o chassi de alumínio pesa só 1,2 kg.",
                "Processador: Intel Core i7 de 13ª geração\nMemória: 16 GB DDR5\nArmazenamento: SSD NVMe de 512 GB\nTela: 14 polegadas OLED 2.8K\nBateria: até 14 horas\nPeso: 1,2 kg\nGarantia: 12 meses",
                6499m, 7299m, 12, true, "1593642632823-8f785ba67e45"),
            New("notebooks", "Notebook Gamer Vortex 15", "RTX 4060, Intel Core i7 e tela de 165 Hz para jogar e criar.",
                "Desempenho de desktop em um notebook. A RTX 4060 roda os lançamentos em alta qualidade e o sistema de refrigeração com duas ventoinhas mantém o desempenho estável em sessões longas.",
                "Processador: Intel Core i7 de 14ª geração\nPlaca de vídeo: NVIDIA RTX 4060 8 GB\nMemória: 16 GB DDR5\nArmazenamento: SSD NVMe de 1 TB\nTela: 15,6 polegadas, 165 Hz\nTeclado: retroiluminado RGB\nGarantia: 12 meses",
                8999m, null, 6, true, "1603302576837-37561b2e2302"),
            New("notebooks", "Notebook Office 15", "Core i5, 8 GB de RAM e SSD de 256 GB para o trabalho do dia a dia.",
                "Uma escolha segura para escritório e estudos: inicia rápido, tem teclado numérico completo e webcam Full HD para reuniões.",
                "Processador: Intel Core i5 de 12ª geração\nMemória: 8 GB DDR4\nArmazenamento: SSD de 256 GB\nTela: 15,6 polegadas Full HD\nWebcam: 1080p\nGarantia: 12 meses",
                3799m, 4199m, 20, false, "1618424181497-157f25b6ddd5"),
            New("computadores", "PC Gamer Titan Ryzen 7 RTX 4070", "Ryzen 7, RTX 4070 Super, 32 GB de RAM e water cooler de 360 mm.",
                "Montado e testado pela nossa equipe técnica, com cable management caprichado e fonte certificada. Chega pronto para ligar e jogar em 1440p.",
                "Processador: AMD Ryzen 7 7800X3D\nPlaca de vídeo: RTX 4070 Super 12 GB\nMemória: 32 GB DDR5 6000 MHz\nArmazenamento: SSD NVMe de 2 TB\nRefrigeração: water cooler 360 mm\nFonte: 850 W 80 Plus Gold\nGarantia: 12 meses",
                10999m, 11999m, 4, true, "1587202372775-e229f172b9d7"),
            New("componentes", "Placa de vídeo RTX 4070 Super 12 GB", "Ray tracing, DLSS 3 e 12 GB de memória GDDR6X.",
                "Ideal para jogos em 1440p com tudo no máximo e para acelerar renderização e edição de vídeo.",
                "Memória: 12 GB GDDR6X\nInterface: PCIe 4.0\nSaídas: 3x DisplayPort, 1x HDMI\nConsumo: 220 W\nFonte recomendada: 650 W\nGarantia: 24 meses",
                4299m, 4799m, 8, true, "1591488320449-011701bb6704"),
            New("componentes", "Processador Ryzen 7 7800X3D", "8 núcleos, 16 threads e 3D V-Cache para jogos.",
                "Um dos processadores mais rápidos para jogos, com cache 3D que reduz gargalos e consumo eficiente.",
                "Núcleos: 8\nThreads: 16\nFrequência: até 5,0 GHz\nCache: 96 MB L3\nSoquete: AM5\nTDP: 120 W\nGarantia: 36 meses",
                2399m, 2699m, 15, false, "1591799264318-7e6ef8ddb7ea"),
            New("componentes", "Memória DDR5 32 GB (2x16) 6000 MHz", "Kit dual channel com baixa latência e perfil EXPO/XMP.",
                "Mais fôlego para multitarefa, jogos e máquinas virtuais. Dissipador de alumínio de perfil baixo, compatível com a maioria dos coolers.",
                "Capacidade: 32 GB (2x16 GB)\nFrequência: 6000 MHz\nLatência: CL30\nTensão: 1,35 V\nGarantia: vitalícia",
                899m, null, 25, false, "1562976540-1502c2145186"),
            New("perifericos", "Teclado mecânico RGB TKL", "Switches táteis, layout ABNT2 e iluminação RGB por tecla.",
                "Formato tenkeyless que libera espaço para o mouse, teclas PBT duráveis e cabo USB-C removível.",
                "Switch: tátil (marrom)\nLayout: ABNT2 TKL\nTeclas: PBT double shot\nConexão: USB-C\nIluminação: RGB por tecla\nGarantia: 12 meses",
                349m, 429m, 40, false, "1629429407759-01cd3d7cfb38"),
            New("perifericos", "Mouse sem fio ergonômico", "Sensor de 4000 DPI, cliques silenciosos e bateria de 70 dias.",
                "Desenho que apoia a mão inteira, conexão por receptor USB ou Bluetooth e troca rápida entre três dispositivos.",
                "Sensor: óptico 4000 DPI\nConexão: 2,4 GHz e Bluetooth\nBateria: até 70 dias\nBotões: 6\nGarantia: 12 meses",
                189m, null, 50, false, "1527864550417-7fd91fc51a46"),
            New("perifericos", "Monitor 27 polegadas QHD 165 Hz", "Painel IPS 2560x1440, 1 ms e HDR10.",
                "Imagem nítida e fluida para jogos e trabalho, com cores calibradas de fábrica e base com ajuste de altura.",
                "Tamanho: 27 polegadas\nResolução: 2560x1440\nTaxa: 165 Hz\nPainel: IPS 1 ms\nEntradas: 2x HDMI, 1x DisplayPort\nGarantia: 12 meses",
                1899m, 2199m, 10, true, "1585792180666-f7347c490ee2"),
            New("perifericos", "Headset sem fio com cancelamento de ruído", "Cancelamento ativo, 30 horas de bateria e microfone com redução de eco.",
                "Confortável para reuniões longas e para ouvir música com graves profundos. Conecta em dois aparelhos ao mesmo tempo.",
                "Cancelamento de ruído: ativo\nBateria: até 30 horas\nConexão: Bluetooth 5.3\nMicrofone: duplo com redução de eco\nGarantia: 12 meses",
                799m, null, 18, false, "1618366712010-f4ae9c647dcb"),
            New("redes", "Roteador Wi-Fi 6 AX3000", "Dual band, até 3000 Mbps e cobertura para casas de até 150 m².",
                "Mais velocidade e menos travamentos com dezenas de aparelhos conectados. Configuração pelo aplicativo em poucos minutos.",
                "Padrão: Wi-Fi 6 (802.11ax)\nVelocidade: até 3000 Mbps\nBandas: 2,4 GHz e 5 GHz\nPortas: 4x Gigabit\nAntenas: 4 externas\nGarantia: 24 meses",
                599m, 699m, 22, false, "1606904825846-647eb07f5be2"),
            New("redes", "Switch gerenciável 24 portas Gigabit", "VLAN, QoS e montagem em rack para redes corporativas.",
                "Controle total da rede da empresa com VLANs, priorização de tráfego e monitoramento pela interface web.",
                "Portas: 24x Gigabit + 4x SFP\nGerenciamento: web e CLI\nRecursos: VLAN, QoS, LACP\nMontagem: rack 19 polegadas\nGarantia: 36 meses",
                1290m, null, 7, false, "1520869562399-e772f042f422"),
            New("softwares", "Antivírus Shield Pro (1 ano, 3 dispositivos)", "Proteção em tempo real, firewall e VPN incluída.",
                "Licença digital entregue por e-mail após a confirmação do pagamento. Protege computadores e celulares contra vírus, golpes e sites falsos.",
                "Validade: 12 meses\nDispositivos: 3\nSistemas: Windows, macOS, Android e iOS\nEntrega: digital",
                129.90m, 179.90m, 999, false, "1531297484001-80022131f5a1"),
            New("softwares", "Suíte Office Plus (licença vitalícia)", "Editor de textos, planilhas e apresentações para 1 computador.",
                "Pacote de escritório completo com compatibilidade com os formatos mais usados. Licença vitalícia, sem mensalidade.",
                "Aplicativos: textos, planilhas e apresentações\nLicença: vitalícia\nComputadores: 1\nEntrega: digital",
                449m, null, 999, false, "1621839673705-6617adf9e890"),
            New("impressoras", "Impressora multifuncional laser", "Imprime, copia e digitaliza com Wi-Fi e frente e verso automático.",
                "Rápida e econômica para pequenos escritórios: até 30 páginas por minuto e toner de alto rendimento.",
                "Funções: impressão, cópia e digitalização\nVelocidade: até 30 ppm\nConexão: Wi-Fi, USB e rede\nFrente e verso: automático\nGarantia: 12 meses",
                1599m, null, 9, false, "1612815154858-60aa4c59eaa6"),

            New("assistencia-tecnica", "Formatação com backup", "Reinstalação do sistema com backup dos seus arquivos e programas essenciais.",
                "Seu computador volta a ficar rápido. Fazemos backup de até 100 GB, reinstalamos o sistema, drivers e programas essenciais e devolvemos tudo organizado.",
                "Prazo: até 48 horas\nBackup: até 100 GB\nInclui: drivers e programas essenciais\nAtendimento: na loja ou com retirada\nGarantia: 30 dias",
                149m, null, 0, true, "1484807352052-23338990c6c6"),
            New("assistencia-tecnica", "Manutenção preventiva e limpeza", "Limpeza interna, troca de pasta térmica e revisão completa.",
                "Evita superaquecimento e prolonga a vida útil do equipamento. Indicada a cada 12 meses para notebooks e desktops.",
                "Prazo: até 24 horas\nInclui: limpeza interna e pasta térmica\nRelatório: estado de bateria, disco e temperatura\nGarantia: 90 dias",
                189m, null, 0, false, "1563770660941-20978e870e26"),
            New("assistencia-tecnica", "Diagnóstico e reparo de hardware", "Diagnóstico técnico e orçamento para reparo de placas e componentes.",
                "Investigamos defeitos de placa, tela, teclado, fonte e conectores. O valor do diagnóstico é abatido se você aprovar o reparo.",
                "Prazo do diagnóstico: até 48 horas\nOrçamento: sem compromisso\nPeças: originais ou compatíveis com garantia\nGarantia do reparo: 90 dias",
                99m, null, 0, false, "1581092160562-40aa08e78837"),
            New("redes-e-cabeamento", "Instalação e configuração de redes", "Projeto, instalação e configuração de redes cabeadas e Wi-Fi.",
                "Rede estável para empresas e residências: mapeamento de cobertura, configuração de roteadores e switches, segmentação de convidados e documentação final.",
                "Atendimento: presencial\nInclui: até 10 pontos de acesso configurados\nEntrega: documentação da rede\nGarantia: 90 dias",
                450m, null, 0, true, "1573164713988-8665fc963095"),
            New("redes-e-cabeamento", "Cabeamento estruturado (por ponto)", "Passagem de cabo Cat6, crimpagem, certificação e identificação.",
                "Infraestrutura organizada e certificada para escritórios. O valor é por ponto de rede instalado.",
                "Cabo: Cat6\nInclui: tomada, patch cord e identificação\nCertificação: teste de cada ponto\nGarantia: 12 meses",
                120m, null, 0, false, "1544197150-b99a580bb7a8"),
            New("seguranca", "Auditoria de segurança e firewall", "Análise de vulnerabilidades, configuração de firewall e relatório.",
                "Identificamos pontos fracos na rede e nos computadores da empresa, configuramos o firewall e entregamos um plano de ação priorizado.",
                "Atendimento: presencial ou remoto\nInclui: varredura de vulnerabilidades e firewall\nEntrega: relatório com plano de ação\nPrazo: até 5 dias úteis",
                1200m, null, 0, false, "1550751827-4bd374c3f58b"),
            New("consultoria-em-ti", "Consultoria em TI (hora técnica)", "Planejamento de infraestrutura, compras e migração para a nuvem.",
                "Um especialista para ajudar sua empresa a decidir com segurança: dimensionamento de equipamentos, licenças, backup e migração de serviços.",
                "Formato: presencial ou videochamada\nCobrança: por hora\nEntrega: resumo com recomendações",
                220m, null, 0, false, "1504384308090-c894fdcc538d"),
            New("suporte-remoto", "Suporte remoto mensal (até 10 computadores)", "Atendimento remoto ilimitado em horário comercial para sua equipe.",
                "Resolvemos problemas de sistema, e-mail, impressoras e programas sem precisar de visita, com monitoramento e atualizações incluídos.",
                "Computadores: até 10\nHorário: segunda a sexta, das 8h às 18h\nTempo de resposta: até 2 horas\nInclui: monitoramento e atualizações",
                399m, 499m, 0, true, "1563986768609-322da13575f3"),
            New("hospedagem-de-sites", "Hospedagem de sites Business (mensal)", "SSD NVMe, SSL grátis, e-mails profissionais e backup diário.",
                "Seu site rápido e no ar, com certificado SSL, contas de e-mail com seu domínio e suporte técnico em português.",
                "Armazenamento: 50 GB SSD NVMe\nSites: até 5\nE-mails: 20 contas\nBackup: diário\nDisponibilidade: 99,9%",
                39.90m, null, 0, false, "1451187580459-43490279c0fa"),

            New("notebooks-locacao", "Notebook corporativo i5 para locação", "Core i5, 16 GB de RAM, Windows e pacote de escritório instalados.",
                "Para treinamentos, eventos e equipes temporárias. Entregamos configurado, com mochila e carregador.",
                "Processador: Intel Core i5\nMemória: 16 GB\nArmazenamento: SSD de 256 GB\nInclui: mochila e carregador\nLocação mínima: 1 dia",
                59m, null, 30, true, "1588872657578-7efd1f1555ed"),
            New("projetores", "Projetor Full HD 4000 lumens", "Imagem brilhante mesmo em salas iluminadas, com HDMI e tela de 100 polegadas.",
                "Perfeito para palestras, aulas e eventos corporativos. Acompanha tela retrátil, cabo HDMI de 10 metros e controle remoto.",
                "Resolução: Full HD 1920x1080\nBrilho: 4000 lumens\nEntradas: HDMI e VGA\nInclui: tela de 100 polegadas e cabo HDMI\nLocação mínima: 1 dia",
                89m, null, 8, false, "1626379953822-baec19c3accd"),
            New("servidores", "Servidor rack 2U Xeon", "Xeon de 16 núcleos, 64 GB de RAM e discos em RAID para projetos temporários.",
                "Capacidade extra para migrações, testes de carga e picos de demanda, com instalação do sistema operacional incluída.",
                "Processador: Intel Xeon de 16 núcleos\nMemória: 64 GB ECC\nArmazenamento: 4x SSD de 960 GB em RAID 10\nRede: 2x 10 GbE\nLocação mínima: 1 dia",
                249m, null, 4, false, "1558494949-ef010cbdcc31"),
            New("roteadores", "Roteador 4G/5G corporativo", "Internet móvel de alta velocidade para eventos, obras e contingência.",
                "Internet onde não há cabo: conecte até 64 dispositivos com chip 4G ou 5G e gerenciamento remoto.",
                "Rede: 4G e 5G\nDispositivos: até 64\nWi-Fi: dual band\nInclui: chip de dados com franquia de 100 GB\nLocação mínima: 1 dia",
                39m, null, 12, false, "1606904825846-647eb07f5be2")
        };
        db.Items.AddRange(items);

        db.Banners.AddRange(
            new Banner { Title = "Semana Tech: notebooks, placas e periféricos em oferta", Subtitle = "Descontos por tempo limitado e frete grátis nas compras acima de R$ 499.", ImageUrl = "/banners/semana-tech.webp", CtaLabel = "Ver ofertas", CtaHref = "/ofertas", SortOrder = 1 },
            new Banner { Title = "Assistência técnica com retirada grátis", Subtitle = "Formatação, manutenção e reparo com diagnóstico em até 48 horas.", ImageUrl = "/banners/assistencia-tecnica.webp", CtaLabel = "Conhecer os serviços", CtaHref = "/servicos", SortOrder = 2 },
            new Banner { Title = "Equipamentos para alugar, do evento ao escritório", Subtitle = "Notebooks, projetores, servidores e roteadores a partir de R$ 39 por dia.", ImageUrl = "/banners/locacao-equipamentos.webp", CtaLabel = "Ver locação", CtaHref = "/locacao", SortOrder = 3 });

        db.SaveChanges();

        string[] comments =
        [
            "Chegou antes do prazo e muito bem embalado.",
            "Excelente custo-benefício, recomendo.",
            "Atendimento rápido e equipe muito atenciosa.",
            "Funciona perfeitamente, superou minhas expectativas.",
            "Bom, só achei que poderia ter mais opções de configuração.",
            "Resolveram tudo no mesmo dia, voltarei a contratar.",
            "Usamos no evento da empresa e não tivemos nenhum problema.",
            "Preço justo e suporte que responde de verdade."
        ];
        int[] ratings = [5, 4, 5, 5, 3, 5, 4, 5];
        var random = new Random(42);
        foreach (var item in items)
        {
            var reviewers = customers.OrderBy(_ => random.Next()).Take(random.Next(2, 5));
            foreach (var reviewer in reviewers)
            {
                var k = random.Next(comments.Length);
                db.Reviews.Add(new Review { Item = item, User = reviewer, Rating = ratings[k], Comment = comments[k], CreatedAt = now.AddDays(-random.Next(1, 25)).AddHours(-random.Next(0, 23)) });
            }
        }

        Order NewOrder(User user, DateTime createdAt, OrderStatus status, PaymentMethod payment, params (Item Item, int Quantity, int? Days)[] lines)
        {
            var orderItems = lines.Select(l => new OrderItem
            {
                Item = l.Item, Type = l.Item.Type, Name = l.Item.Name, ImageUrl = l.Item.ImageUrl, UnitPrice = l.Item.Price,
                Quantity = l.Quantity, RentalDays = l.Item.Type == ItemType.Rental ? l.Days ?? 1 : null,
                Total = PriceCalculator.LineTotal(l.Item.Type, l.Item.Price, l.Quantity, l.Days ?? 1)
            }).ToList();
            var subtotal = orderItems.Sum(i => i.Total);
            var zip = user.ZipCode ?? "01310100";
            var shipping = PriceCalculator.NeedsShipping(orderItems.Select(i => i.Type)) ? PriceCalculator.ShippingOptions(zip, subtotal)[0] : null;
            return new Order
            {
                User = user, CreatedAt = createdAt, Status = status, PaymentMethod = payment,
                ShippingMethod = shipping?.Method, Subtotal = subtotal, Shipping = shipping?.Price ?? 0, Total = subtotal + (shipping?.Price ?? 0),
                ZipCode = zip, Address = user.Address ?? "Avenida Paulista, 1000, São Paulo, SP", Items = orderItems
            };
        }

        Item ByName(string name) => items.First(i => i.Name == name);
        var orders = new List<Order>
        {
            NewOrder(demo, now.AddDays(-12).AddHours(-3), OrderStatus.Completed, PaymentMethod.Card, (ByName("Notebook UltraBook Pro 14"), 1, null), (ByName("Mouse sem fio ergonômico"), 1, null)),
            NewOrder(demo, now.AddDays(-5).AddHours(-6), OrderStatus.Processing, PaymentMethod.Pix, (ByName("Formatação com backup"), 1, null), (ByName("Suporte remoto mensal (até 10 computadores)"), 1, null)),
            NewOrder(demo, now.AddDays(-1).AddHours(-2), OrderStatus.Received, PaymentMethod.Boleto, (ByName("Projetor Full HD 4000 lumens"), 1, 3), (ByName("Roteador 4G/5G corporativo"), 1, 3))
        };

        var others = customers.Skip(1).ToList();
        var payments = Enum.GetValues<PaymentMethod>();
        for (var i = 0; i < 26; i++)
        {
            var daysAgo = i % 14;
            var status = daysAgo switch
            {
                <= 1 => OrderStatus.Received,
                <= 4 => OrderStatus.Processing,
                <= 7 => OrderStatus.Shipped,
                _ => OrderStatus.Completed
            };
            if (i == 9) status = OrderStatus.Canceled;
            var lines = items.OrderBy(_ => random.Next()).Take(random.Next(1, 4))
                .Select(item => (item, item.Type == ItemType.Product ? random.Next(1, 3) : 1, (int?)(item.Type == ItemType.Rental ? random.Next(2, 6) : null)))
                .ToArray();
            orders.Add(NewOrder(others[i % others.Count], now.AddDays(-daysAgo).AddHours(-random.Next(1, 12)), status, payments[i % payments.Length], lines));
        }
        db.Orders.AddRange(orders);
        db.SaveChanges();
    }

    private static User NewUser(string name, string email, string password, Role role, DateTime createdAt)
    {
        var user = new User { Name = name, Email = email, Role = role, CreatedAt = createdAt };
        user.PasswordHash = AuthService.HashPassword(user, password);
        return user;
    }
}
