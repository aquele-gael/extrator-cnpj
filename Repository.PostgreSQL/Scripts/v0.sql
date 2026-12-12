
-- Enable PostGIS (as of 3.0 contains just geometry/geography)
CREATE EXTENSION IF NOT EXISTS postgis;
-- enable raster support (for 3+)
CREATE EXTENSION IF NOT EXISTS postgis_raster;
-- Enable Topology
CREATE EXTENSION IF NOT EXISTS postgis_topology;

-- Contains information about currently installed versions
CREATE TABLE IF NOT EXISTS public.DBUPGRADE (
    VERSION INT PRIMARY KEY,
    DATEINSTALLED TIMESTAMP NOT NULL
);

CREATE TABLE IF NOT EXISTS public.DBCONFIG (
    ID SERIAL PRIMARY KEY,
    NAME TEXT UNIQUE NOT NULL,
    VALUE TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS public.LASTUPDATED (
    NOME TEXT PRIMARY KEY
);

-- Tabela com as chaves de API a serem usadas para autenticação
CREATE TABLE IF NOT EXISTS public.ApiKeys (nome character varying (64) PRIMARY KEY, chave uuid unique not null);

-- Tabela para guardar as alterações de endereço na tabela estabelecimento
CREATE TABLE IF NOT EXISTS public.HistEndEstab (
    cnpjbasico character varying(8) NOT NULL,
    cnpjordem character varying(4) NOT NULL,
    cnpjdigitoverificador character varying(2) NOT NULL,
    tipodelogradouro character varying(124),
    logradouro character varying(1024),
    numero character varying(124),
    complemento character varying(1024),
    bairro character varying(1024),
    cep character varying(8),
    uf character varying(2),
    codigomunicipio character varying(30),
    dataAlteracao TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (cnpjbasico, cnpjordem, cnpjdigitoverificador)
);

CREATE TABLE IF NOT EXISTS public.cnae
(
    codigo character varying(30) NOT NULL,
    descricao character varying(512) NOT NULL,
    PRIMARY KEY (codigo)
);

CREATE TABLE IF NOT EXISTS public.motivosituacaocadastral
(
    codigo character varying(30) NOT NULL,
    descricao character varying(512) NOT NULL,
    PRIMARY KEY (codigo)
);

CREATE TABLE IF NOT EXISTS public.municipio
(
    codigo character varying(30) NOT NULL,
    descricao character varying(512) NOT NULL,
    PRIMARY KEY (codigo)
);

CREATE TABLE IF NOT EXISTS public.naturezajuridica
(
    codigo character varying(30) NOT NULL,
    descricao character varying(512) NOT NULL,
    PRIMARY KEY (codigo)
);

CREATE TABLE IF NOT EXISTS public.pais
(
    codigo character varying(30) NOT NULL,
    nome character varying(124) NOT NULL,
    PRIMARY KEY (codigo)
);

CREATE TABLE IF NOT EXISTS public.qualificacaodesocio
(
    codigo character varying(30) NOT NULL,
    descricao character varying(512) NOT NULL,
    PRIMARY KEY (codigo)
);

CREATE TABLE IF NOT EXISTS public.endereco
(
    cnpjbasico character varying(8) NOT NULL,
    cnpjordem character varying(4) NOT NULL,
    cnpjdigitoverificador character varying(2) NOT NULL,
    tipodelogradouro character varying(124),
    logradouro character varying(1024),
    numero character varying(124),
    complemento character varying(1024),
    bairro character varying(1024),
    cep character varying(11),
    uf character varying(2),
    codigomunicipio character varying(30),
    nomedacidadenoexterior character varying(124),
    codigopais character varying(30),
    geolocation geography(POINT) NULL,
    accuracy NUMERIC NOT NULL DEFAULT 0,
    consultadoGeolocation boolean NOT NULL DEFAULT FALSE,
    ultimaAlteracaoEndereco TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (cnpjbasico, cnpjordem, cnpjdigitoverificador)
);

CREATE INDEX IF NOT EXISTS endereco_geo_idx ON public.endereco USING GIST ( geolocation );
CREATE INDEX IF NOT EXISTS endereco_idx_1 ON public.endereco (consultadoGeolocation);
CREATE INDEX IF NOT EXISTS endereco_idx_2 ON public.endereco (codigomunicipio);
CREATE INDEX IF NOT EXISTS endereco_idx_3 ON public.endereco (codigopais);
