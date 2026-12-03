<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/logo-escuro.png">
  <img src="docs/logo-claro.png" alt="Tudo Incluso Store" width="320">
</picture>

# Tudo Incluso Store API

API REST da Tudo Incluso Store, um web commerce de informática que reúne venda de produtos, prestação de serviços e locação de equipamentos. O nome brinca com a sigla: TI de Tudo Incluso e de Tecnologia da Informação.

Ela atende os dois front-ends do projeto:

* [tudo-incluso-store](https://github.com/fiuzaheitor/tudo-incluso-store): site do cliente
* [tudo-incluso-admin](https://github.com/fiuzaheitor/tudo-incluso-admin): painel administrativo

## Stack

* C# com ASP.NET Core 9 (Web API com controllers)
* Entity Framework Core 9 com PostgreSQL (Npgsql)
* Autenticação JWT (Bearer) e senhas com hash PBKDF2 do ASP.NET Identity

## Como rodar

Pré-requisitos: .NET SDK 9 e um PostgreSQL 14 ou mais novo.

Subindo o banco com Docker:

```bash
docker compose up -d
```

Ou crie um banco `tudoincluso` num PostgreSQL local e ajuste a connection string em `appsettings.json` (ou na variável de ambiente `ConnectionStrings__Default`).

Rodando a API:

```bash
dotnet run
```

A API sobe em `http://localhost:5080`. Na primeira execução as tabelas são criadas e o banco recebe dados de exemplo (categorias, produtos, serviços, locações, banners, pedidos e avaliações).

### Configuração

| Chave | Padrão | Uso |
| --- | --- | --- |
| `ConnectionStrings:Default` | `Host=localhost;Port=5432;Database=tudoincluso;Username=postgres;Password=postgres` | Banco PostgreSQL |
| `Jwt:Key` | chave de desenvolvimento | Assinatura dos tokens, troque em produção |
| `Cors:Origins` | `http://localhost:3000`, `http://localhost:3001` | Front-ends liberados |

### Usuários de demonstração

| Perfil | E-mail | Senha |
| --- | --- | --- |
| Administrador | `admin@tudoincluso.dev` | `Admin@123` |
| Cliente | `cliente@tudoincluso.dev` | `Cliente@123` |

### Testes

As regras de preço, frete e geração de slug têm testes unitários com xUnit:

```bash
dotnet test tests/TudoInclusoApi.Tests
```

## Estrutura

```
Program.cs                 inicialização: serviços, banco, autenticação e rotas
Controllers/               recebem as requisições HTTP e chamam os services
  Admin/                   rotas do painel, restritas a administradores
Services/                  regras de negócio (catálogo, pedidos, frete, login, painel)
Models/                    entidades do banco
  Enums/                   tipos fixos: tipo de item, status do pedido, pagamento...
DTOs/
  Requests/                dados que chegam nas requisições
  Queries/                 filtros e paginação das listagens
  Responses/               formatos devolvidos em JSON
Mappings/                  conversão das entidades para os formatos de resposta
Data/                      DbContext e dados de exemplo da primeira execução
Common/                    erros da API, paginação, slug e utilitários de texto
Extensions/                registro dos serviços usado pelo Program.cs
tests/                     testes unitários das regras de preço, frete e slug
```

Os controllers não têm regra de negócio: validam o acesso, chamam um service e devolvem a resposta. Quando uma regra não é atendida, o service lança uma `ApiException`, e o `ApiExceptionHandler` transforma em `{ "message": "..." }` com o status certo.

## Convenções

* JSON em camelCase, datas em ISO 8601 (UTC) e valores monetários como número decimal em reais.
* Rotas autenticadas recebem o header `Authorization: Bearer <token>`.
* Erros retornam `{ "message": "..." }` com status 400, 401, 403, 404 ou 409.
* Os ids nas rotas são numéricos. Uma rota com id que não é número responde 404 sem corpo.
* Listas paginadas aceitam `page` (padrão 1) e `pageSize` (padrão 12, máximo 100) e retornam:

```json
{ "items": [], "total": 0, "page": 1, "pageSize": 12 }
```

### Valores fixos

* `type` do item ou categoria: `product` (venda), `service` (serviço) ou `rental` (locação)
* `status` do pedido: `received`, `processing`, `shipped`, `completed` ou `canceled`
* `paymentMethod`: `pix`, `card` ou `boleto` (pagamento simulado)
* `shippingMethod`: `standard` ou `express`
* `role` do usuário: `customer` ou `admin`

Preço de produto é por unidade, de serviço é o valor base e de locação é por dia. O total de uma linha de locação é `unitPrice * quantity * rentalDays`.

O estoque (`stock`) só é controlado para produtos: o pedido confere e desconta o estoque deles. Em serviços o campo fica 0 e em locações indica quantas unidades a loja tem, apenas como informação.

## Modelos

```ts
type User = {
  id: number; name: string; email: string; phone: string | null;
  role: "customer" | "admin";
  zipCode: string | null; address: string | null; city: string | null; state: string | null;
  createdAt: string;
};

type Category = { id: number; name: string; slug: string; type: ItemType; icon: string; itemCount: number };

type ItemCard = {
  id: number; type: ItemType; name: string; slug: string; shortDescription: string;
  imageUrl: string; price: number; oldPrice: number | null;
  rating: number; reviewCount: number; featured: boolean; stock: number;
  category: { id: number; name: string; slug: string };
};

type ItemDetail = ItemCard & {
  description: string;
  specs: string;
  reviews: Review[];
};

type AdminItem = ItemCard & { description: string; specs: string; active: boolean; categoryId: number; createdAt: string };

type Review = { id: number; userName: string; rating: number; comment: string; createdAt: string };

type Banner = {
  id: number; title: string; subtitle: string; imageUrl: string;
  ctaLabel: string; ctaHref: string; active: boolean; sortOrder: number;
};

type Order = {
  id: number; code: string; status: OrderStatus; paymentMethod: string;
  shippingMethod: string | null;
  subtotal: number; shipping: number; total: number;
  zipCode: string; address: string; createdAt: string;
  items: OrderItem[];
  customer: { id: number; name: string; email: string } | null;
};

type OrderItem = {
  id: number; itemId: number | null; type: ItemType; name: string; imageUrl: string;
  unitPrice: number; quantity: number; rentalDays: number | null; total: number;
};
```

* `oldPrice` preenchido indica item em oferta.
* `specs` é texto com uma especificação por linha no formato `Rótulo: valor`.
* `icon` é o nome de um ícone do [Lucide](https://lucide.dev/icons) (`laptop`, `cpu`, `wrench`...).
* `imageUrl` é uma URL https completa ou um caminho começando com `/` (por exemplo `/banners/semana-tech.webp`), que aponta para um arquivo da pasta `public` do site.
* `customer` só vem preenchido nas rotas de administração.

## Endpoints

### Autenticação e conta

| Método | Rota | Corpo | Resposta |
| --- | --- | --- | --- |
| POST | `/api/auth/register` | `{ name, email, password, phone? }` | `201 { token, user }` |
| POST | `/api/auth/login` | `{ email, password }` | `{ token, user }` |
| POST | `/api/auth/forgot-password` | `{ email }` | `{ message }` (recuperação simulada, nenhum e-mail é enviado) |
| GET | `/api/me` | | `User` |
| PUT | `/api/me` | `{ name, phone, zipCode, address, city, state }` | `User` |

Senha com no mínimo 6 caracteres. E-mail repetido no cadastro retorna 409.

### Catálogo

| Método | Rota | Resposta |
| --- | --- | --- |
| GET | `/api/categories?type=` | `Category[]` |
| GET | `/api/items` | `Paged<ItemCard>` |
| GET | `/api/items/{slug}` | `ItemDetail` |
| GET | `/api/banners` | `Banner[]` (só os ativos, em ordem) |
| POST | `/api/items/{id}/reviews` | `201 Review`, autenticado, corpo `{ rating, comment }` |

Filtros de `/api/items`: `type`, `category` (slug), `q` (busca no nome e na descrição), `offer=true`, `featured=true` e `sort` (`relevance`, `price_asc`, `price_desc`, `rating`, `newest`).

Cada cliente tem uma avaliação por item. Avaliar de novo substitui a anterior. `rating` vai de 1 a 5.

### Frete e pedidos

| Método | Rota | Corpo | Resposta |
| --- | --- | --- | --- |
| POST | `/api/shipping/quote` | `{ zipCode, items: [{ itemId, quantity, rentalDays? }] }` | `ShippingQuote` |
| POST | `/api/orders` | ver abaixo | `201 Order`, autenticado |
| GET | `/api/orders/me` | | `Order[]`, autenticado, mais recentes primeiro |

```ts
type ShippingQuote = {
  required: boolean;
  subtotal: number;
  options: { method: "standard" | "express"; name: string; price: number; days: number }[];
};
```

O frete é fictício: varia pela região do CEP (primeiro dígito), o econômico é grátis acima de R$ 499 e carrinhos só com serviços não pagam frete (`required: false`, `options` vazio).

Corpo do pedido:

```json
{
  "items": [{ "itemId": 1, "quantity": 1, "rentalDays": null }],
  "zipCode": "77000000",
  "address": "Quadra 104 Norte, Palmas, TO",
  "shippingMethod": "standard",
  "paymentMethod": "pix"
}
```

Preços e frete são recalculados no servidor. Item inativo, sem estoque ou com `rentalDays` fora de 1 a 90 retorna 400.

### Administração

Todas exigem token de um usuário com `role` igual a `admin`.

| Método | Rota | Corpo ou filtros | Resposta |
| --- | --- | --- | --- |
| GET | `/api/admin/stats` | | `Stats` |
| GET | `/api/admin/items` | `type`, `q`, `page`, `pageSize` | `Paged<AdminItem>` (inclui inativos) |
| GET | `/api/admin/items/{id}` | | `AdminItem` |
| POST | `/api/admin/items` | `ItemInput` | `201 AdminItem` |
| PUT | `/api/admin/items/{id}` | `ItemInput` | `AdminItem` |
| DELETE | `/api/admin/items/{id}` | | `204` |
| GET | `/api/admin/categories` | | `Category[]` |
| POST | `/api/admin/categories` | `{ name, type, icon }` | `201 Category` |
| PUT | `/api/admin/categories/{id}` | `{ name, type, icon }` | `Category` |
| DELETE | `/api/admin/categories/{id}` | | `204`, ou `409` se tiver itens |
| GET | `/api/admin/banners` | | `Banner[]` (todos) |
| POST | `/api/admin/banners` | `BannerInput` | `201 Banner` |
| PUT | `/api/admin/banners/{id}` | `BannerInput` | `Banner` |
| DELETE | `/api/admin/banners/{id}` | | `204` |
| GET | `/api/admin/orders` | `status`, `q` (código, nome ou e-mail), `page`, `pageSize` | `Paged<Order>` |
| GET | `/api/admin/orders/{id}` | | `Order` |
| PATCH | `/api/admin/orders/{id}/status` | `{ status }` | `Order` |
| GET | `/api/admin/customers` | `q`, `page`, `pageSize` | `Paged<Customer>` (só usuários com `role` igual a `customer`) |
| GET | `/api/admin/reviews` | `page`, `pageSize` | `Paged<AdminReview>` |
| DELETE | `/api/admin/reviews/{id}` | | `204` |

```ts
type ItemInput = {
  type: ItemType; name: string; shortDescription: string; description: string; specs: string;
  imageUrl: string; price: number; oldPrice: number | null; stock: number;
  featured: boolean; active: boolean; categoryId: number;
};

type BannerInput = Omit<Banner, "id">;

type Customer = {
  id: number; name: string; email: string; phone: string | null; role: string;
  createdAt: string; ordersCount: number; totalSpent: number;
};

type AdminReview = Review & { itemId: number; itemName: string; itemSlug: string };

type Stats = {
  revenue: number; ordersCount: number; customersCount: number; itemsCount: number; averageTicket: number;
  revenueByDay: { date: string; total: number }[];
  ordersByStatus: { status: OrderStatus; count: number }[];
  revenueByType: { type: ItemType; total: number }[];
  topItems: { itemId: number | null; name: string; quantity: number; revenue: number }[];
  recentOrders: Order[];
};
```

Mudar o status para `canceled` devolve ao estoque os produtos do pedido, e um pedido cancelado não pode ser reaberto (400).

`revenueByDay` traz os últimos 14 dias (formato `yyyy-MM-dd`, dias sem venda vêm com 0). Pedidos cancelados não entram no faturamento. O slug do item é gerado a partir do nome. Excluir um item mantém os pedidos antigos, que guardam nome, imagem e preço da época da compra.
