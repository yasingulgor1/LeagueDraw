# Kubernetes deployment

Bu klasör Adesso League Draw API için Kubernetes manifest'lerini içerir.

## Gereksinimler

- `kubectl` yapılandırılmış bir cluster'a bağlı olmalı
- Docker image önce build edilip registry'ye push edilmeli (veya minikube/kind ile local image kullanılmalı)

## Sırayla uygulama

```bash
# Repo kökünden
kubectl apply -f k8s/namespace.yaml
kubectl apply -f k8s/configmap.yaml
kubectl apply -f k8s/deployment.yaml
kubectl apply -f k8s/service.yaml
# İsteğe bağlı (external erişim):
# kubectl apply -f k8s/ingress.yaml
```

Tek komutla:

```bash
kubectl apply -f k8s/
```

## Local cluster'da image kullanımı

Image'ı cluster'ın görebileceği şekilde yükleyin:

**Minikube:**
```bash
eval $(minikube docker-env)
docker build -t leaguedraw-api:latest .
```

**Kind:**
```bash
docker build -t leaguedraw-api:latest .
kind load docker-image leaguedraw-api:latest
```

## Doğrulama

```bash
kubectl -n adesso-leaguedraw get pods
kubectl -n adesso-leaguedraw get svc
kubectl -n adesso-leaguedraw port-forward svc/leaguedraw-api 8080:80
# Ardından: curl http://localhost:8080/health
```

## Dosyalar

| Dosya | Açıklama |
|-------|----------|
| `namespace.yaml` | `adesso-leaguedraw` namespace |
| `configmap.yaml` | Loglama vb. ayarlar |
| `deployment.yaml` | Deployment + PVC (SQLite verisi için) |
| `service.yaml` | ClusterIP Service (port 80 → 8080) |
| `ingress.yaml` | Opsiyonel; external erişim için |
