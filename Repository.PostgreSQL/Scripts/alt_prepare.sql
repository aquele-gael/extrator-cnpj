
-- replace {{SCHEMA}}

CREATE SCHEMA IF NOT EXISTS {{SCHEMA}};

CREATE TABLE IF NOT EXISTS {{SCHEMA}}.empresa
(
    cnpjbasico character varying(8) NOT NULL,
    razaosocial character varying(512) NOT NULL,
    codigonaturezajuridica character varying(30) NOT NULL,
    codigoqualificacaoresponsavel character varying(30) NOT NULL,
    capitalsocial numeric NOT NULL,
    porte character varying(2) NOT NULL,
    entefederativo character varying(64) NOT NULL,
    PRIMARY KEY (cnpjbasico)
);

DROP TABLE IF EXISTS {{SCHEMA}}.simplesmei;

CREATE TABLE {{SCHEMA}}.simplesmei
(
    cnpjbasico character varying(8) PRIMARY KEY,
    opcaopelosimples character varying(5) NOT NULL,
    datadeopcaopelosimples date,
    datadeexclusaodosimples date,
    opcaopelomei character varying(5) NOT NULL,
    datadeopcaopelomei date,
    datadeexclusaodomei date
);

DROP TABLE IF EXISTS {{SCHEMA}}.socio;

CREATE TABLE {{SCHEMA}}.socio
(
    cnpjbasico character varying(8) NOT NULL,
    identificadorsocio integer NOT NULL,
    nomesocio character varying(512) NOT NULL,
    cnpjcpfsocio character varying(124) NOT NULL,
    codigoqualificacaodesocio character varying(30) NOT NULL,
    dataentradasociedade date,
    codigopais character varying(30),
    cpfrepresentantelegal character varying(124),
    nomerepresentantelegal character varying(512),
    codigoqualificacaodorepresentantelegal character varying(30),
    faixaetaria integer,
    CONSTRAINT socio_pk PRIMARY KEY (cnpjbasico, cnpjcpfsocio)
);

DROP TABLE IF EXISTS {{SCHEMA}}.estabelecimento;

CREATE TABLE {{SCHEMA}}.estabelecimento
(
    cnpjbasico character varying(8) NOT NULL,
    cnpjordem character varying(4) NOT NULL,
    cnpjdigitoverificador character varying(2) NOT NULL,
    identificadormatrizfilial integer NOT NULL,
    nomefantasia character varying(1024) NOT NULL,
    situacaocadastral character varying(3),
    datasituacaocadastral date,
    codigomotivosituacaocadastral character varying(30),
    datainicioatividade date NOT NULL,
    codigocnaefiscalprincipal character varying(30) NOT NULL,
    cnaefiscalsecundaria character varying(1024),
    ddd1 character varying(4),
    telefone1 character varying(10),
    ddd2 character varying(4),
    telefone2 character varying(10),
    ddddofax character varying(4),
    fax character varying(10),
    correioeletronico character varying(512),
    situacaoespecial character varying(30),
    datasituacaoespecial date,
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
    PRIMARY KEY (cnpjbasico, cnpjordem, cnpjdigitoverificador)
);
