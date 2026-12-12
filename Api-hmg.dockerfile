FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build-env

WORKDIR /build 

COPY . ./

RUN dotnet restore ./API/API.csproj -s "https://api.nuget.org/v3/index.json;https://www.myget.org/F/protobuf-net/api/v3/index.json"

RUN dotnet publish ./API/API.csproj -c Release -o /saida

FROM mcr.microsoft.com/dotnet/aspnet:6.0

RUN apt-get update && \
    apt-get install -yq tzdata && \
    ln -fs /usr/share/zoneinfo/America/Sao_Paulo /etc/localtime && \
    dpkg-reconfigure -f noninteractive tzdata

ENV LANG=pt_BR.UTF-8

RUN apt-get install -y locales && \
    sed -i -e "s/# $LANG.*/$LANG UTF-8/" /etc/locale.gen && \
    dpkg-reconfigure --frontend=noninteractive locales && \
    update-locale LANG=$LANG

WORKDIR /app/

COPY --from=build-env /saida . 

ENV ASPNETCORE_URLS=http://+:7098
EXPOSE 7098

ENTRYPOINT ["dotnet", "API.dll", "--environment=Development"]
