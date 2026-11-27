# Docker run Befehl:
``` sh
docker run --hostname=5df26ce59abc --env=POSTGRES_PASSWORD=postgres --env=POSTGRES_USER=postgres --env=PATH=/usr/local/sbin:/usr/local/bin:/usr/sbin:/usr/bin:/sbin:/bin:/usr/lib/postgresql/19/bin --env=GOSU_VERSION=1.20 --env=LANG=en_US.utf8 --env=PG_MAJOR=19 --env=PG_VERSION=19.0-1.pgdg13+1 --env=PGDATA=/var/lib/postgresql/19/docker --volume=/home/fabian/Desktop/Nextcloud/Schule/26 27/SEW/27.11/Docker Data/:/var/lib/postgresql --volume=/var/lib/postgresql --network=bridge -p 5433:5432 --restart=no --log-driver=local --runtime=runc -d postgres:latest
```