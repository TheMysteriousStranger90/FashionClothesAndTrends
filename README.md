# FashionClothesAndTrends

![Image 1](Screenshots/Screen1.png)

FashionClothesAndTrends is a comprehensive web application designed to help users discover, purchase, and manage the latest fashion trends. The application offers a wide range of features including browsing clothing items, managing wishlists, applying discount coupons, user authentication, and much more.

## Features

- **User Authentication and Authorization**: Secure login and registration.
- **Clothing Items Management**: Browse, search, and manage clothing items.
- **Wishlist Management**: Add items to wishlist and manage them.
- **Comments and Reviews**: Add and view comments on clothing items.
- **Favorites**: Mark clothing items as favorites and manage them.
- **Likes and Dislikes**: Like or dislike comments.
- **Order Management**: Create and manage orders.
- **Order History**: View order history.
- **Payments**: Handle payments and payment intents.
- **Notifications**: Notify users about discounts on wishlist items.
- **Photo Management**: Upload and manage photos for clothing items.
- **Ratings**: Rate clothing items.
- **Comprehensive Monitoring**: Integrated OpenTelemetry, Prometheus, and Grafana for distributed tracing, metrics, and infrastructure monitoring.
- **Centralized Logging**: Utilizes Elasticsearch and Kibana for centralized logging and analysis.

## Technology Stack

**Backend**
- .NET 10 (LTS), C# 14, ASP.NET Core MVC controllers with API versioning
- Clean Architecture: Domain, Application, Infrastructure, WebAPI; Repository + Unit of Work + Specifications
- Entity Framework Core 10 with SQL Server; ASP.NET Core Identity with JWT bearer authentication
- AutoMapper 17 (free Community licence for non-commercial use; see Configuration)
- Errors returned as RFC 9457 ProblemDetails with a stable `code` (for example `orders.already-paid`)
- Redis for the basket and response caching; SignalR for discount notifications; Hangfire for background jobs
- Stripe payments (PaymentIntents) and Cloudinary photo storage
- Serilog, OpenTelemetry (OTLP, Prometheus `/metrics`), health checks; Elasticsearch, Kibana and Grafana in Docker
- Tests: xUnit, Moq, FluentAssertions 6

**Frontend** (`src/ClientApp`)
- Angular 22: standalone components, signals, zoneless change detection (no zone.js), built-in control flow, OnPush everywhere, lazy-loaded routes
- Angular Material 3 theme built on design tokens, with light and dark colour schemes
- Self-hosted Bodoni Moda and Hanken Grotesk fonts; Material Symbols icons loaded as a subset
- Stripe.js card elements; Vitest for unit tests; esbuild application builder

## Infrastructure

The application is designed to be containerized using Docker, enabling easy deployment and scaling. The following services are included in the Docker Compose configuration:

*   **webapi**: The ASP.NET Core Web API application.
*   **redis**: Redis cache for improving performance.
*   **sql**: SQL Server database for persistent data storage.
*   **elasticsearch**: Elasticsearch for logging and searching.
*   **kibana**: Kibana for visualizing Elasticsearch data.
*   **prometheus**: Prometheus for monitoring application metrics.
*   **grafana**: Grafana for creating dashboards and visualizing metrics.

## Docker Compose Configuration

The `docker-compose.yml` file defines the services, networks, and volumes required to run the application. Key aspects of the configuration include:

*   **Networks**: A bridge network (`app_network`) is used to enable communication between the containers.
*   **Volumes**: Persistent volumes are used for storing data for SQL Server, Redis, Elasticsearch, Prometheus, and Grafana.
*   **Environment Variables**: Environment variables are used to configure the services, including database passwords, Redis passwords, and other settings.
*   **Health Checks**: Health checks are defined for each service to ensure that they are running correctly.
*   **Monitoring**: Prometheus and Grafana are configured to monitor the application's performance and health.
*   **Logging**: Elasticsearch and Kibana are used for centralized logging and analysis.

## Running the Application

Requirements: .NET SDK 10 (pinned in `global.json`), Node.js 24+, Docker.

### Configuration and secrets

No secrets live in `appsettings.json`. Provide them through a `.env` file (copy `.env.example`, loaded at startup) or through user secrets:

```bash
dotnet user-secrets --project src/FashionClothesAndTrends.WebAPI set "Token:Key" "<a long random string>"
dotnet user-secrets --project src/FashionClothesAndTrends.WebAPI set "StripeSettings:SecretKey" "sk_test_..."
dotnet user-secrets --project src/FashionClothesAndTrends.WebAPI set "StripeSettings:WhSecret" "whsec_..."
dotnet user-secrets --project src/FashionClothesAndTrends.WebAPI set "CloudinarySettings:ApiSecret" "..."
dotnet user-secrets --project src/FashionClothesAndTrends.WebAPI set "AutoMapper:LicenseKey" "..."
```

The full list of settings is in `.env.example`. AutoMapper runs without a key but logs a licence warning; a free Community key is available at https://automapper.io.

The Stripe **publishable** key used by the browser is in `src/ClientApp/src/environments/*.ts`. It is safe to ship; the secret key stays on the server.

#### Stripe webhook

Orders become "Paid" only when Stripe calls `POST /api/payments/webhook`. In the Stripe Dashboard create an endpoint for `https://<your host>/api/payments/webhook` with:

- API version `2026-12-16.endive`, or a later one ending in `.endive`: Stripe.net 53 rejects events from other release trains;
- snapshot payloads (not thin events);
- the events `payment_intent.succeeded` and `payment_intent.payment_failed`.

Then put the endpoint's signing secret into `StripeSettings:WhSecret`. A rejected event is answered with 400 `payments.invalid-webhook`, and the log says why.

### Backend

```bash
docker compose up -d sql redis          # databases only
dotnet run --project src/FashionClothesAndTrends.WebAPI
```

Migrations are applied and seed data (brands, products, users) is created on startup. The API listens on https://localhost:5001, Swagger is at `/swagger`.

### Frontend

```bash
cd src/ClientApp
npm ci
npm start            # https://localhost:4200
npm run test:ci      # unit tests (Vitest)
npm run build        # production build into dist/client-app/browser
```

Icons come from the Material Symbols font, subset to the names listed in `src/index.html`. When a template uses a new icon, add its name to that list in alphabetical order.

### Tests

```bash
dotnet build FashionClothesAndTrends.sln
dotnet test FashionClothesAndTrends.sln
```

## Observability Endpoints

The Web API now exposes the following production-focused observability endpoints:

- `/health`: aggregated application health report
- `/health/live`: liveness probe for orchestrators and container health checks
- `/health/ready`: readiness probe including infrastructure dependencies
- `/metrics`: Prometheus scrape endpoint backed by OpenTelemetry metrics

For distributed tracing and metrics export to an external collector, configure `OpenTelemetry:Otlp:Endpoint`.

## Background Jobs Dashboard

The Hangfire dashboard is at `/jobs` and is open to administrators only. Sign in to the client as an administrator and choose **Admin → Background jobs**: the API exchanges the access token for a one-hour cookie that is valid for `/jobs` only. Opening `/jobs` directly without it returns 401, and signing out ends the session.

The dashboard's "Back to site" link points to `/admin`; set `Hangfire:BackUrl` when the client lives at another address.

## Configuration
### Running the Application Fully in Docker

1. For running ASP.NET Core with HTTPS inside Docker, you need to generate a self-signed certificate. You can do this by running the following command in your terminal:
```bash
openssl req -x509 -newkey rsa:2048 -keyout key.pem -out cert.pem -days 365 -nodes -subj '/CN=localhost'
```
2. Then need converts the key and certificate to a .pfx file:
```bash
openssl pkcs12 -export -out localhost.pfx -inkey key.pem -in cert.pem -password pass:MyPass@word90_
```
3. After that, you need to copy the generated localhost.pfx file to the FashionClothesAndTrends.WebAPI/certs folder.
4. Run the application using Docker by executing the following command in your terminal:
To ensure a clean rebuild of your images.
```bash
docker-compose build --no-cache
```
To start the application using the newly built images.
```bash
docker-compose up --build
```
This will start all the services, including SQL Server and Redis, in Docker containers.

![Image 31](Screenshots/ScreenExampleDocker1.png)
![Image 32](Screenshots/ScreenExampleDocker2.png)
![Image 33](Screenshots/ScreenExampleDocker3.png)

### Production with TLS

`docker-compose.prod.yml` publishes nginx only, on ports 80 and 443 (plus Prometheus and Grafana on their own ports). nginx redirects HTTP to HTTPS, ends TLS, serves the client and proxies `/api`, `/notify` and `/jobs` to the API, which listens on plain HTTP inside the private Docker network.

1. Put `fullchain.pem` and `privkey.pem` from your certificate authority into `certs/prod` (ignored by git), or point `TLS_CERT_DIR` in `.env` at another folder.
2. In `.env`, set `Cors__AllowedOrigins__0` to the public address of the shop, for example `https://shop.example.com`.
3. Start the stack:

```bash
docker compose -f docker-compose.prod.yml up -d --build
```

After renewing the certificate, reload nginx without downtime:

```bash
docker compose -f docker-compose.prod.yml exec client nginx -s reload
```

The API takes the visitor's address and scheme from the `X-Forwarded-*` headers only when they come from `APP_NETWORK_SUBNET` (`172.30.0.0/24` by default). Change that variable if the range is already in use. If another proxy or CDN stands in front of nginx, nginx sees that proxy's address, so configure nginx's `real_ip` module for it; otherwise all visitors share one rate limit.

nginx sends HSTS for one year, including subdomains. Make sure every subdomain works over HTTPS before you go live.

## Seeded accounts (local development only)

The seed data creates an administrator, `admin@example.com` with the password `Pa$$w0rd`, and two buyers (`buyer1@example.com`, `buyer2@example.com`) with the same password. Change or remove them before deploying anywhere public.

## Database Diagram
![Image 1](Screenshots/FashionClothesAndTrendsDB.png)

## Screenshots
![Image 2](Screenshots/Screen2.png)
![Image 3](Screenshots/Screen3.png)
![Image 4](Screenshots/Screen4.png)
![Image 5](Screenshots/Screen5.png)
![Image 6](Screenshots/Screen6.png)
![Image 7](Screenshots/Screen7.png)
![Image 8](Screenshots/Screen8.png)
![Image 9](Screenshots/Screen9.png)
![Image 10](Screenshots/Screen10.png)
![Image 11](Screenshots/Screen11.png)
![Image 12](Screenshots/Screen12.png)
![Image 13](Screenshots/Screen13.png)
![Image 14](Screenshots/Screen14.png)
![Image 15](Screenshots/Screen15.png)
![Image 16](Screenshots/Screen16.png)
![Image 17](Screenshots/Screen17.png)
![Image 18](Screenshots/Screen18.png)
![Image 19](Screenshots/Screen19.png)
![Image 20](Screenshots/Screen20.png)
![Image 21](Screenshots/Screen21.png)
![Image 22](Screenshots/Screen22.png)
![Image 23](Screenshots/Screen23.png)
![Image 24](Screenshots/Screen24.png)
![Image 25](Screenshots/Screen25.png)
![Image 26](Screenshots/Screen26.png)
![Image 27](Screenshots/Screen27.png)
![Image 28](Screenshots/Screen28.png)
![Image 29](Screenshots/Screen29.png)
![Image 30](Screenshots/Screen30.png)

## Contributing

Contributions are welcome. Please fork the repository and create a pull request with your changes.

## Author

Bohdan Harabadzhyu (Bogdan Garabagiu)

## License

[MIT](https://choosealicense.com/licenses/mit/)

## YouTube Review
<details>
<summary>Watch Video Review</summary>

[![YouTube](http://i.ytimg.com/vi/uSBj_Nvddto/hqdefault.jpg)](https://www.youtube.com/watch?v=uSBj_Nvddto)
</details>



