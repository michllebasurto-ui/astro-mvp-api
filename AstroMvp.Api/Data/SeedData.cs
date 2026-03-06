using AstroMvp.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace AstroMvp.Api.Data;

public static class SeedData
{
    public static async Task InitializeAsync(AppDbContext context)
    {
        await context.Database.MigrateAsync();

        await SeedUsersAsync(context);
        await SeedTemplatesAsync(context);
        await SeedTenantsAsync(context);
    }

    private static async Task SeedUsersAsync(AppDbContext context)
    {
        if (await context.Users.AnyAsync()) return;

        context.Users.Add(new User
        {
            Email = "admin@astromvp.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
            Name = "Admin User",
            Role = "admin",
            CreatedAt = DateTime.UtcNow
        });

        await context.SaveChangesAsync();
    }

    private static async Task SeedTemplatesAsync(AppDbContext context)
    {
        if (await context.Templates.AnyAsync()) return;

        var templates = new List<Template>
        {
            new Template
            {
                Path = "restaurantes/template-elegante",
                Name = "Restaurante Elegante",
                Category = "restaurantes",
                Description = "Template elegante para restaurantes de alta cocina",
                AvailablePagesJson = """["Home","Menu","Contact"]""",
                PreviewImageUrl = "/previews/restaurantes/template-elegante.jpg",
                IsActive = true
            },
            new Template
            {
                Path = "restaurantes/template-casual",
                Name = "Restaurante Casual",
                Category = "restaurantes",
                Description = "Template casual para restaurantes de comida rápida y hamburguesas",
                AvailablePagesJson = """["Home","Menu","Contact"]""",
                PreviewImageUrl = "/previews/restaurantes/template-casual.jpg",
                IsActive = true
            },
            new Template
            {
                Path = "contadores/template-profesional",
                Name = "Contador Profesional",
                Category = "contadores",
                Description = "Template profesional para contadores y despachos contables",
                AvailablePagesJson = """["Home","Services","Contact"]""",
                PreviewImageUrl = "/previews/contadores/template-profesional.jpg",
                IsActive = true
            },
            new Template
            {
                Path = "customs/tacos-don-pepe",
                Name = "Tacos Don Pepe (Custom)",
                Category = "customs",
                Description = "Template custom para Tacos Don Pepe",
                AvailablePagesJson = """["Home","Menu","Contact"]""",
                PreviewImageUrl = "/previews/customs/tacos-don-pepe.jpg",
                IsActive = true
            }
        };

        context.Templates.AddRange(templates);
        await context.SaveChangesAsync();
    }

    private static async Task SeedTenantsAsync(AppDbContext context)
    {
        if (await context.Tenants.AnyAsync()) return;

        var tenants = new List<Tenant>
        {
            new Tenant
            {
                Slug = "la-bella-italia",
                Subdomain = "labellaitalia",
                TemplatePath = "restaurantes/template-elegante",
                BrandName = "La Bella Italia",
                Logo = "/logos/la-bella-italia.png",
                PrimaryColor = "#8b0000",
                Whatsapp = "+521234567890",
                NavbarLinksJson = """[{"label":"Inicio","href":"/"},{"label":"Menú","href":"/menu"},{"label":"Contacto","href":"/contact"}]""",
                FooterText = "© 2024 La Bella Italia. Todos los derechos reservados.",
                FooterLinksJson = """[{"label":"Política de Privacidad","href":"/privacidad"}]""",
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                Pages = new List<Page>
                {
                    new Page
                    {
                        Path = "/",
                        PageComponent = "Home",
                        MetaTitle = "La Bella Italia - Restaurante Italiano",
                        MetaDescription = "El mejor restaurante italiano de la ciudad. Pasta fresca, pizzas artesanales y vinos selectos.",
                        ContentJson = """{"hero":{"title":"Bienvenidos a La Bella Italia","subtitle":"La auténtica cocina italiana en tu ciudad","ctaText":"Ver Menú","ctaHref":"/menu","image":"/images/la-bella-italia/hero.jpg"},"features":[{"icon":"🍝","title":"Pasta Fresca","description":"Elaborada diariamente con recetas tradicionales italianas"},{"icon":"🍕","title":"Pizza Artesanal","description":"Horneada en horno de leña con ingredientes importados"},{"icon":"🍷","title":"Vinos Selectos","description":"La mejor selección de vinos italianos y nacionales"}]}""",
                        SortOrder = 0,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    },
                    new Page
                    {
                        Path = "/menu",
                        PageComponent = "Menu",
                        MetaTitle = "Menú - La Bella Italia",
                        MetaDescription = "Explora nuestra carta con los mejores platos de la cocina italiana.",
                        ContentJson = """{"categories":[{"name":"Antipasti","items":[{"name":"Bruschetta al Pomodoro","description":"Pan tostado con tomate fresco y albahaca","price":89},{"name":"Tabla de Embutidos","description":"Selección de embutidos italianos con quesos","price":189}]},{"name":"Primi Piatti","items":[{"name":"Spaghetti Carbonara","description":"Spaghetti con panceta, huevo y queso pecorino","price":185},{"name":"Penne all'Arrabbiata","description":"Penne con salsa de tomate picante","price":165},{"name":"Lasagna della Nonna","description":"Lasagna casera con carne y béchamel","price":195}]},{"name":"Pizze","items":[{"name":"Margherita","description":"Salsa de tomate, mozzarella fresca y albahaca","price":165},{"name":"Quattro Stagioni","description":"Jamón, champiñones, alcachofas y aceitunas","price":195},{"name":"Diavola","description":"Salami picante, mozzarella y chile","price":185}]}]}""",
                        SortOrder = 1,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    },
                    new Page
                    {
                        Path = "/contact",
                        PageComponent = "Contact",
                        MetaTitle = "Contacto - La Bella Italia",
                        MetaDescription = "Visítanos o contáctanos para hacer una reservación.",
                        ContentJson = """{"address":"Av. Insurgentes Sur 1234, Col. Del Valle, CDMX","phone":"+52 55 1234 5678","email":"reservaciones@labellaitalia.mx","hours":{"weekdays":"13:00 - 23:00","weekends":"12:00 - 00:00"},"mapEmbed":"https://maps.google.com/?q=La+Bella+Italia+CDMX"}""",
                        SortOrder = 2,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    }
                }
            },
            new Tenant
            {
                Slug = "burger-house",
                Subdomain = "burgerhouse",
                TemplatePath = "restaurantes/template-casual",
                BrandName = "Burger House",
                Logo = "/logos/burger-house.png",
                PrimaryColor = "#f97316",
                Whatsapp = "+529876543210",
                NavbarLinksJson = """[{"label":"Home","href":"/"},{"label":"Menu","href":"/menu"},{"label":"Contact","href":"/contact"}]""",
                FooterText = "© 2024 Burger House. All rights reserved.",
                FooterLinksJson = """[{"label":"Privacy Policy","href":"/privacy"}]""",
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                Pages = new List<Page>
                {
                    new Page
                    {
                        Path = "/",
                        PageComponent = "Home",
                        MetaTitle = "Burger House - The Best Burgers in Town",
                        MetaDescription = "Handcrafted burgers with premium ingredients. Come taste the difference!",
                        ContentJson = """{"hero":{"title":"Real Burgers, Real Flavor","subtitle":"Handcrafted with premium ingredients since 2018","ctaText":"See Menu","ctaHref":"/menu","image":"/images/burger-house/hero.jpg"},"features":[{"icon":"🍔","title":"Premium Burgers","description":"100% beef patties cooked to perfection"},{"icon":"🍟","title":"Crispy Fries","description":"Fresh cut, double-fried golden fries"},{"icon":"🥤","title":"Craft Sodas","description":"House-made sodas and milkshakes"}]}""",
                        SortOrder = 0,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    },
                    new Page
                    {
                        Path = "/menu",
                        PageComponent = "Menu",
                        MetaTitle = "Menu - Burger House",
                        MetaDescription = "Check out our menu with the best burgers, sides, and drinks.",
                        ContentJson = """{"categories":[{"name":"Burgers","items":[{"name":"Classic Burger","description":"Beef patty, lettuce, tomato, onion, pickles","price":129},{"name":"Cheese Burger","description":"Classic with American cheese","price":145},{"name":"BBQ Bacon Burger","description":"Beef patty, bacon, cheddar, BBQ sauce","price":175},{"name":"Double Double","description":"Two patties, two cheese slices","price":195}]},{"name":"Sides","items":[{"name":"Regular Fries","description":"Classic golden fries with sea salt","price":55},{"name":"Onion Rings","description":"Beer-battered onion rings","price":65},{"name":"Loaded Fries","description":"Fries with cheese sauce and bacon bits","price":85}]},{"name":"Drinks","items":[{"name":"Classic Milkshake","description":"Vanilla, chocolate, or strawberry","price":89},{"name":"Craft Soda","description":"House-made flavored sodas","price":45}]}]}""",
                        SortOrder = 1,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    },
                    new Page
                    {
                        Path = "/contact",
                        PageComponent = "Contact",
                        MetaTitle = "Contact - Burger House",
                        MetaDescription = "Find us or get in touch.",
                        ContentJson = """{"address":"Blvd. Adolfo López Mateos 567, Col. San Pedro, Guadalajara","phone":"+52 33 9876 5432","email":"hello@burgerhouse.mx","hours":{"weekdays":"12:00 - 22:00","weekends":"11:00 - 23:00"},"mapEmbed":"https://maps.google.com/?q=Burger+House+Guadalajara"}""",
                        SortOrder = 2,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    }
                }
            },
            new Tenant
            {
                Slug = "cp-martinez",
                Subdomain = "cpmartinez",
                TemplatePath = "contadores/template-profesional",
                BrandName = "C.P. Martínez & Asociados",
                Logo = "/logos/cp-martinez.png",
                PrimaryColor = "#1e40af",
                Whatsapp = "+521112223333",
                NavbarLinksJson = """[{"label":"Inicio","href":"/"},{"label":"Servicios","href":"/services"},{"label":"Contacto","href":"/contact"}]""",
                FooterText = "© 2024 C.P. Martínez & Asociados. Todos los derechos reservados.",
                FooterLinksJson = """[{"label":"Aviso de Privacidad","href":"/privacidad"},{"label":"Términos de Servicio","href":"/terminos"}]""",
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                Pages = new List<Page>
                {
                    new Page
                    {
                        Path = "/",
                        PageComponent = "Home",
                        MetaTitle = "C.P. Martínez & Asociados - Despacho Contable",
                        MetaDescription = "Más de 20 años de experiencia en servicios contables, fiscales y financieros para empresas y personas físicas.",
                        ContentJson = """{"hero":{"title":"Tu Socio Financiero de Confianza","subtitle":"Más de 20 años brindando soluciones contables y fiscales","ctaText":"Conoce nuestros servicios","ctaHref":"/services","image":"/images/cp-martinez/hero.jpg"},"features":[{"icon":"📊","title":"Contabilidad","description":"Contabilidad general y financiera para empresas de todos los tamaños"},{"icon":"📋","title":"Declaraciones Fiscales","description":"ISR, IVA, IMSS e Infonavit al día"},{"icon":"💼","title":"Consultoría Empresarial","description":"Estrategias financieras para el crecimiento de tu negocio"}]}""",
                        SortOrder = 0,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    },
                    new Page
                    {
                        Path = "/services",
                        PageComponent = "Services",
                        MetaTitle = "Servicios - C.P. Martínez & Asociados",
                        MetaDescription = "Conoce todos nuestros servicios contables, fiscales y financieros.",
                        ContentJson = """{"services":[{"icon":"📊","title":"Contabilidad General","description":"Registro y análisis de todas las operaciones financieras de tu empresa. Estados financieros mensuales y anuales.","price":"Desde $2,500/mes"},{"icon":"🏦","title":"Declaraciones Fiscales","description":"Presentación oportuna de declaraciones mensuales y anuales ante el SAT. ISR, IVA, IEPS.","price":"Desde $1,500/declaración"},{"icon":"👥","title":"Nómina","description":"Cálculo y dispersión de nómina, IMSS, Infonavit, FONACOT. Cumplimiento laboral completo.","price":"Desde $800/mes"},{"icon":"📈","title":"Auditoría","description":"Auditoría financiera, fiscal y operativa. Revisión independiente de estados financieros.","price":"Cotización personalizada"},{"icon":"🏢","title":"Constitución de Empresas","description":"Apertura de empresas, RFC, alta en IMSS y trámites ante SIEM y dependencias.","price":"Desde $8,500"},{"icon":"💡","title":"Consultoría Fiscal","description":"Planeación fiscal estratégica, resolución de consultas ante el SAT, defensa fiscal.","price":"$1,200/hora"}]}""",
                        SortOrder = 1,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    },
                    new Page
                    {
                        Path = "/contact",
                        PageComponent = "Contact",
                        MetaTitle = "Contacto - C.P. Martínez & Asociados",
                        MetaDescription = "Contáctanos para una consulta gratuita.",
                        ContentJson = """{"address":"Torre Corporativa, Piso 8, Av. Reforma 1234, Col. Cuauhtémoc, CDMX","phone":"+52 55 1112 2233","email":"contacto@cpmartinez.mx","hours":{"weekdays":"09:00 - 18:00","weekends":"Cerrado"},"mapEmbed":"https://maps.google.com/?q=CP+Martinez+Reforma+CDMX"}""",
                        SortOrder = 2,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    }
                }
            },
            new Tenant
            {
                Slug = "tacos-don-pepe",
                Subdomain = "tacosdonpepe",
                TemplatePath = "customs/tacos-don-pepe",
                BrandName = "Tacos Don Pepe",
                Logo = "/logos/tacos-don-pepe.png",
                PrimaryColor = "#16a34a",
                Whatsapp = "+524445556666",
                NavbarLinksJson = """[{"label":"Inicio","href":"/"},{"label":"Menú","href":"/menu"},{"label":"Contacto","href":"/contact"}]""",
                FooterText = "© 2024 Tacos Don Pepe. Los mejores tacos de la ciudad.",
                FooterLinksJson = """[]""",
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                Pages = new List<Page>
                {
                    new Page
                    {
                        Path = "/",
                        PageComponent = "Home",
                        MetaTitle = "Tacos Don Pepe - Los Mejores Tacos de la Ciudad",
                        MetaDescription = "Tacos auténticos mexicanos desde 1985. Sabor tradicional, ingredientes frescos.",
                        ContentJson = """{"hero":{"title":"Los Mejores Tacos desde 1985","subtitle":"Sabor auténtico, tradición mexicana","ctaText":"Ver Menú","ctaHref":"/menu","image":"/images/tacos-don-pepe/hero.jpg"},"features":[{"icon":"🌮","title":"Tacos Tradicionales","description":"Recetas de más de 40 años, elaboradas con masa fresca diariamente"},{"icon":"🥩","title":"Carnes Frescas","description":"Carne de res y cerdo seleccionada, marinada con especias secretas"},{"icon":"🌿","title":"Salsas Artesanales","description":"Verde, roja y habanero, preparadas cada mañana con chiles frescos"}]}""",
                        SortOrder = 0,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    },
                    new Page
                    {
                        Path = "/menu",
                        PageComponent = "Menu",
                        MetaTitle = "Menú - Tacos Don Pepe",
                        MetaDescription = "Nuestros tacos, quesadillas y antojitos mexicanos.",
                        ContentJson = """{"categories":[{"name":"Tacos","items":[{"name":"Taco de Pastor","description":"Carne de cerdo marinada con achiote, piña y cilantro","price":25},{"name":"Taco de Suadero","description":"Carne de res tierna con cilantro y cebolla","price":25},{"name":"Taco de Bistec","description":"Bistec de res a la plancha con guacamole","price":28},{"name":"Taco de Chorizo","description":"Chorizo mexicano con papas","price":22},{"name":"Taco de Nopales","description":"Nopales asados con queso y salsa","price":20}]},{"name":"Quesadillas","items":[{"name":"Quesadilla de Queso","description":"Tortilla de maíz con queso Oaxaca derretido","price":35},{"name":"Quesadilla de Flor de Calabaza","description":"Con queso y epazote","price":40},{"name":"Quesadilla de Huitlacoche","description":"El caviar mexicano con queso","price":45}]},{"name":"Bebidas","items":[{"name":"Agua Fresca","description":"Jamaica, horchata o limón","price":20},{"name":"Refresco","description":"Coca-Cola, Sidral o Jarritos","price":25}]}]}""",
                        SortOrder = 1,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    },
                    new Page
                    {
                        Path = "/contact",
                        PageComponent = "Contact",
                        MetaTitle = "Contacto - Tacos Don Pepe",
                        MetaDescription = "Encuéntranos en el mercado o pide a domicilio.",
                        ContentJson = """{"address":"Mercado Benito Juárez, Local 15, San Luis Potosí, SLP","phone":"+52 44 4555 6666","email":"tacosdonpepe@gmail.com","hours":{"weekdays":"08:00 - 20:00","weekends":"07:00 - 22:00"},"mapEmbed":"https://maps.google.com/?q=Tacos+Don+Pepe+SLP"}""",
                        SortOrder = 2,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    }
                }
            }
        };

        context.Tenants.AddRange(tenants);
        await context.SaveChangesAsync();
    }
}
