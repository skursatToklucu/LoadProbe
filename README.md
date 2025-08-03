# LoadProbe

Basit bir .NET 9 Minimal API demo projesi.  
Amaç: yük altında HTTP endpoint’leri, Prometheus metrikleri ve Grafana ile gözlemlenebilirlik göstermek.

---

## 🚀 Özellikler

- **Minimal API**: `/health`, `/metrics`, `/echo`, `/bulk`, `/work`  
- **OpenTelemetry + Prometheus** exporter  
- **K6** ile smoke/stress/spike/soak test senaryoları  
- **Docker Compose**: API + Prometheus + Grafana  
- **Kubernetes manifests** (kustomize ile overlay)  

---

## 📋 Gereksinimler

- [.NET 9 SDK](https://dotnet.microsoft.com/)  
- [Docker & Docker Compose](https://docs.docker.com/)  
- [k6](https://k6.io/) (ya da Docker ile `loadimpact/k6`)  

---

## 🛠️ Lokal Çalıştırma

1. Kaynak kodu derleme:  
   ```bash
   dotnet build
   ```
2. API’yi direkt çalıştırma:
   ```bash
   dotnet run --project LoadProbe
   ```
3. Veya Docker Compose ile tümünü ayağa kaldirmak:
   ```bash
   docker compose up -d
   ```
  - **API**: [http://localhost:8080/health](http://localhost:8080/health)
  - **Metrics**: [http://localhost:8080/metrics](http://localhost:8080/metrics)
  - **Prometheus UI**: [http://localhost:9090](http://localhost:9090)
  - **Grafana UI**: [http://localhost:3000](http://localhost:3000) _(admin/admin)_

---

## ⚡ Yük Testleri (k6)

```bash
# smoke
k6 run tests/k6/smoke.js

# stress
k6 run tests/k6/stress.js

# spike
k6 run tests/k6/spike.js

# soak
k6 run tests/k6/soak.js
```
---

## 📈 Observability

Grafana’da yeni bir panel ekleyip aşağıdaki sorguları kullanın:

- **RPS**
  ```promql
  sum(rate(http_server_request_duration_seconds_count[1m]))
  ```
- **p(95) Latency**
  ```promql
  histogram_quantile(0.95, sum(rate(http_server_request_duration_seconds_bucket[5m])) by (le))
  ```
- **Active Connections**
  ```promql
  kestrel_active_connections
  ```
--- 
## ☸️ Kubernetes

```bash
kubectl apply -k deploy/k8s/overlays/dev
kubectl get pods
```
- Base manifest: `deploy/k8s/base`
- Dev overlay: `deploy/k8s/overlays/dev/kustomization.yaml`
- Probes: `/health` readiness & liveness
- HPA: CPU hedefi %60






   
