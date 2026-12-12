
-- replace {{SCHEMA}}

-- Estabelecimento
DROP INDEX IF EXISTS estabelecimento_idx_1;
DROP INDEX IF EXISTS estabelecimento_idx_2;
CREATE INDEX IF NOT EXISTS estabelecimento_idx_1 ON {{SCHEMA}}.estabelecimento ( codigocnaefiscalprincipal );