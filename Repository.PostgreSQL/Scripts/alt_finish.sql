
-- replace {{SCHEMA}}

CREATE OR REPLACE VIEW public.empresa AS SELECT * FROM {{SCHEMA}}.empresa;
CREATE OR REPLACE VIEW public.simplesmei AS SELECT * FROM {{SCHEMA}}.simplesmei;
CREATE OR REPLACE VIEW public.socio AS SELECT * FROM {{SCHEMA}}.socio;
CREATE OR REPLACE VIEW public.estabelecimento AS SELECT * FROM {{SCHEMA}}.estabelecimento;
