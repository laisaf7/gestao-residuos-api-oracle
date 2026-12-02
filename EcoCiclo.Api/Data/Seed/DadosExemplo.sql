-- Dados de exemplo (mesmos da API Java). Gerado a partir de src/main/resources/db/migration.
-- Bloco PL/SQL unico: o EF Core executa um comando por vez no Oracle.
BEGIN

-- V2: tipos de residuo, pontos, descartes, coletas e notificacoes
INSERT INTO TIPO_RESIDUO (
    ID_TIPO_RESIDUO,
    NOME,
    CATEGORIA,
    COR_IDENTIFICACAO,
    DESTINACAO_CORRETA,
    IMPACTO_AMBIENTAL,
    ATIVO
)
VALUES (
    SEQ_TIPO_RESIDUO.NEXTVAL,
    'PAPEL',
    'RECICLAVEL',
    'AZUL',
    'Encaminhar para coleta seletiva de papel e posterior reciclagem.',
    'O descarte inadequado aumenta o volume de residuos enviados para aterros.',
    'S'
);

INSERT INTO TIPO_RESIDUO (
    ID_TIPO_RESIDUO,
    NOME,
    CATEGORIA,
    COR_IDENTIFICACAO,
    DESTINACAO_CORRETA,
    IMPACTO_AMBIENTAL,
    ATIVO
)
VALUES (
    SEQ_TIPO_RESIDUO.NEXTVAL,
    'PLASTICO',
    'RECICLAVEL',
    'VERMELHO',
    'Encaminhar para coleta seletiva de plastico e posterior reciclagem.',
    'O descarte inadequado pode provocar acumulacao de residuos no ambiente.',
    'S'
);

INSERT INTO TIPO_RESIDUO (
    ID_TIPO_RESIDUO,
    NOME,
    CATEGORIA,
    COR_IDENTIFICACAO,
    DESTINACAO_CORRETA,
    IMPACTO_AMBIENTAL,
    ATIVO
)
VALUES (
    SEQ_TIPO_RESIDUO.NEXTVAL,
    'VIDRO',
    'RECICLAVEL',
    'VERDE',
    'Encaminhar para ponto de coleta destinado a materiais de vidro.',
    'O descarte inadequado pode causar acidentes e aumentar residuos no ambiente.',
    'S'
);

INSERT INTO TIPO_RESIDUO (
    ID_TIPO_RESIDUO,
    NOME,
    CATEGORIA,
    COR_IDENTIFICACAO,
    DESTINACAO_CORRETA,
    IMPACTO_AMBIENTAL,
    ATIVO
)
VALUES (
    SEQ_TIPO_RESIDUO.NEXTVAL,
    'METAL',
    'RECICLAVEL',
    'AMARELO',
    'Encaminhar para coleta seletiva de metais e posterior reciclagem.',
    'A separacao inadequada dificulta o reaproveitamento do material.',
    'S'
);

INSERT INTO TIPO_RESIDUO (
    ID_TIPO_RESIDUO,
    NOME,
    CATEGORIA,
    COR_IDENTIFICACAO,
    DESTINACAO_CORRETA,
    IMPACTO_AMBIENTAL,
    ATIVO
)
VALUES (
    SEQ_TIPO_RESIDUO.NEXTVAL,
    'ELETRONICO',
    'ESPECIAL',
    'LARANJA',
    'Encaminhar para ponto especifico de coleta de residuos eletronicos.',
    'Equipamentos eletronicos necessitam de destinacao adequada para evitar contaminacao ambiental.',
    'S'
);

INSERT INTO PONTO_COLETA (
    ID_PONTO_COLETA,
    ID_TIPO_RESIDUO,
    NOME,
    DESCRICAO,
    ENDERECO,
    BAIRRO,
    CIDADE,
    ESTADO,
    CEP,
    CAPACIDADE_KG,
    QUANTIDADE_ATUAL_KG,
    PERCENTUAL_OCUPACAO,
    LIMITE_ALERTA_PERCENTUAL,
    STATUS,
    DATA_INSTALACAO,
    DATA_ULTIMA_COLETA,
    ATIVO
)
VALUES (
    SEQ_PONTO_COLETA.NEXTVAL,
    1,
    'Ponto de Papel - Administrativo',
    'Ponto destinado ao descarte de papel do setor administrativo.',
    'Avenida Principal, 100',
    'Centro',
    'Sao Paulo',
    'SP',
    '01000-000',
    100,
    30,
    30,
    80,
    'DISPONIVEL',
    TO_DATE('10/01/2026', 'DD/MM/YYYY'),
    TO_DATE('20/09/2026', 'DD/MM/YYYY'),
    'S'
);

INSERT INTO PONTO_COLETA (
    ID_PONTO_COLETA,
    ID_TIPO_RESIDUO,
    NOME,
    DESCRICAO,
    ENDERECO,
    BAIRRO,
    CIDADE,
    ESTADO,
    CEP,
    CAPACIDADE_KG,
    QUANTIDADE_ATUAL_KG,
    PERCENTUAL_OCUPACAO,
    LIMITE_ALERTA_PERCENTUAL,
    STATUS,
    DATA_INSTALACAO,
    DATA_ULTIMA_COLETA,
    ATIVO
)
VALUES (
    SEQ_PONTO_COLETA.NEXTVAL,
    2,
    'Ponto de Plastico - Refeitorio',
    'Ponto destinado ao descarte de materiais plasticos.',
    'Avenida Principal, 100',
    'Centro',
    'Sao Paulo',
    'SP',
    '01000-000',
    120,
    48,
    40,
    80,
    'DISPONIVEL',
    TO_DATE('10/01/2026', 'DD/MM/YYYY'),
    TO_DATE('18/09/2026', 'DD/MM/YYYY'),
    'S'
);

INSERT INTO PONTO_COLETA (
    ID_PONTO_COLETA,
    ID_TIPO_RESIDUO,
    NOME,
    DESCRICAO,
    ENDERECO,
    BAIRRO,
    CIDADE,
    ESTADO,
    CEP,
    CAPACIDADE_KG,
    QUANTIDADE_ATUAL_KG,
    PERCENTUAL_OCUPACAO,
    LIMITE_ALERTA_PERCENTUAL,
    STATUS,
    DATA_INSTALACAO,
    DATA_ULTIMA_COLETA,
    ATIVO
)
VALUES (
    SEQ_PONTO_COLETA.NEXTVAL,
    3,
    'Ponto de Vidro - Copa',
    'Ponto destinado ao descarte de recipientes de vidro.',
    'Rua das Flores, 250',
    'Jardim Central',
    'Sao Paulo',
    'SP',
    '02000-000',
    80,
    20,
    25,
    75,
    'DISPONIVEL',
    TO_DATE('15/02/2026', 'DD/MM/YYYY'),
    TO_DATE('15/09/2026', 'DD/MM/YYYY'),
    'S'
);

INSERT INTO PONTO_COLETA (
    ID_PONTO_COLETA,
    ID_TIPO_RESIDUO,
    NOME,
    DESCRICAO,
    ENDERECO,
    BAIRRO,
    CIDADE,
    ESTADO,
    CEP,
    CAPACIDADE_KG,
    QUANTIDADE_ATUAL_KG,
    PERCENTUAL_OCUPACAO,
    LIMITE_ALERTA_PERCENTUAL,
    STATUS,
    DATA_INSTALACAO,
    DATA_ULTIMA_COLETA,
    ATIVO
)
VALUES (
    SEQ_PONTO_COLETA.NEXTVAL,
    4,
    'Ponto de Metal - Manutencao',
    'Ponto destinado ao descarte de materiais metalicos.',
    'Rua Industrial, 400',
    'Distrito Industrial',
    'Sao Paulo',
    'SP',
    '03000-000',
    100,
    40,
    40,
    80,
    'DISPONIVEL',
    TO_DATE('20/02/2026', 'DD/MM/YYYY'),
    TO_DATE('12/09/2026', 'DD/MM/YYYY'),
    'S'
);

INSERT INTO PONTO_COLETA (
    ID_PONTO_COLETA,
    ID_TIPO_RESIDUO,
    NOME,
    DESCRICAO,
    ENDERECO,
    BAIRRO,
    CIDADE,
    ESTADO,
    CEP,
    CAPACIDADE_KG,
    QUANTIDADE_ATUAL_KG,
    PERCENTUAL_OCUPACAO,
    LIMITE_ALERTA_PERCENTUAL,
    STATUS,
    DATA_INSTALACAO,
    DATA_ULTIMA_COLETA,
    ATIVO
)
VALUES (
    SEQ_PONTO_COLETA.NEXTVAL,
    5,
    'Ponto de Eletronicos - Tecnologia',
    'Ponto destinado ao descarte de equipamentos e componentes eletronicos.',
    'Rua da Tecnologia, 500',
    'Centro Empresarial',
    'Sao Paulo',
    'SP',
    '04000-000',
    50,
    10,
    20,
    70,
    'DISPONIVEL',
    TO_DATE('05/03/2026', 'DD/MM/YYYY'),
    TO_DATE('10/09/2026', 'DD/MM/YYYY'),
    'S'
);

INSERT INTO DESCARTE (
    ID_DESCARTE,
    ID_PONTO_COLETA,
    ID_TIPO_RESIDUO,
    DATA_DESCARTE,
    QUANTIDADE_KG,
    ORIGEM,
    DESCARTE_CORRETO,
    OBSERVACAO
)
VALUES (
    SEQ_DESCARTE.NEXTVAL,
    1,
    1,
    TO_DATE('25/09/2026 09:10', 'DD/MM/YYYY HH24:MI'),
    30,
    'Administrativo',
    'S',
    'Descarte de documentos e papeis utilizados.'
);

INSERT INTO DESCARTE (
    ID_DESCARTE,
    ID_PONTO_COLETA,
    ID_TIPO_RESIDUO,
    DATA_DESCARTE,
    QUANTIDADE_KG,
    ORIGEM,
    DESCARTE_CORRETO,
    OBSERVACAO
)
VALUES (
    SEQ_DESCARTE.NEXTVAL,
    2,
    2,
    TO_DATE('25/09/2026 12:30', 'DD/MM/YYYY HH24:MI'),
    48,
    'Refeitorio',
    'S',
    'Descarte de embalagens plasticas.'
);

INSERT INTO DESCARTE (
    ID_DESCARTE,
    ID_PONTO_COLETA,
    ID_TIPO_RESIDUO,
    DATA_DESCARTE,
    QUANTIDADE_KG,
    ORIGEM,
    DESCARTE_CORRETO,
    OBSERVACAO
)
VALUES (
    SEQ_DESCARTE.NEXTVAL,
    3,
    3,
    TO_DATE('26/09/2026 15:20', 'DD/MM/YYYY HH24:MI'),
    20,
    'Copa',
    'S',
    'Descarte de recipientes de vidro.'
);

INSERT INTO DESCARTE (
    ID_DESCARTE,
    ID_PONTO_COLETA,
    ID_TIPO_RESIDUO,
    DATA_DESCARTE,
    QUANTIDADE_KG,
    ORIGEM,
    DESCARTE_CORRETO,
    OBSERVACAO
)
VALUES (
    SEQ_DESCARTE.NEXTVAL,
    4,
    4,
    TO_DATE('27/09/2026 10:45', 'DD/MM/YYYY HH24:MI'),
    40,
    'Manutencao',
    'S',
    'Descarte de pecas e componentes metalicos.'
);

INSERT INTO DESCARTE (
    ID_DESCARTE,
    ID_PONTO_COLETA,
    ID_TIPO_RESIDUO,
    DATA_DESCARTE,
    QUANTIDADE_KG,
    ORIGEM,
    DESCARTE_CORRETO,
    OBSERVACAO
)
VALUES (
    SEQ_DESCARTE.NEXTVAL,
    5,
    5,
    TO_DATE('28/09/2026 14:15', 'DD/MM/YYYY HH24:MI'),
    10,
    'Tecnologia',
    'S',
    'Descarte de pequenos componentes eletronicos.'
);

INSERT INTO COLETA (
    ID_COLETA,
    ID_PONTO_COLETA,
    DATA_SOLICITACAO,
    DATA_AGENDADA,
    DATA_COLETA,
    QUANTIDADE_COLETADA_KG,
    STATUS,
    DESTINO_FINAL,
    OBSERVACAO
)
VALUES (
    SEQ_COLETA.NEXTVAL,
    1,
    TO_DATE('19/09/2026', 'DD/MM/YYYY'),
    TO_DATE('20/09/2026', 'DD/MM/YYYY'),
    TO_DATE('20/09/2026', 'DD/MM/YYYY'),
    82,
    'CONCLUIDA',
    'Central de triagem de materiais reciclaveis',
    'Coleta de papel concluida.'
);

INSERT INTO COLETA (
    ID_COLETA,
    ID_PONTO_COLETA,
    DATA_SOLICITACAO,
    DATA_AGENDADA,
    DATA_COLETA,
    QUANTIDADE_COLETADA_KG,
    STATUS,
    DESTINO_FINAL,
    OBSERVACAO
)
VALUES (
    SEQ_COLETA.NEXTVAL,
    2,
    TO_DATE('17/09/2026', 'DD/MM/YYYY'),
    TO_DATE('18/09/2026', 'DD/MM/YYYY'),
    TO_DATE('18/09/2026', 'DD/MM/YYYY'),
    98,
    'CONCLUIDA',
    'Cooperativa de reciclagem',
    'Coleta de plastico concluida.'
);

INSERT INTO COLETA (
    ID_COLETA,
    ID_PONTO_COLETA,
    DATA_SOLICITACAO,
    DATA_AGENDADA,
    DATA_COLETA,
    QUANTIDADE_COLETADA_KG,
    STATUS,
    DESTINO_FINAL,
    OBSERVACAO
)
VALUES (
    SEQ_COLETA.NEXTVAL,
    3,
    TO_DATE('14/09/2026', 'DD/MM/YYYY'),
    TO_DATE('15/09/2026', 'DD/MM/YYYY'),
    TO_DATE('15/09/2026', 'DD/MM/YYYY'),
    62,
    'CONCLUIDA',
    'Central de reciclagem de vidro',
    'Coleta de vidro concluida.'
);

INSERT INTO COLETA (
    ID_COLETA,
    ID_PONTO_COLETA,
    DATA_SOLICITACAO,
    DATA_AGENDADA,
    DATA_COLETA,
    QUANTIDADE_COLETADA_KG,
    STATUS,
    DESTINO_FINAL,
    OBSERVACAO
)
VALUES (
    SEQ_COLETA.NEXTVAL,
    4,
    TO_DATE('11/09/2026', 'DD/MM/YYYY'),
    TO_DATE('12/09/2026', 'DD/MM/YYYY'),
    TO_DATE('12/09/2026', 'DD/MM/YYYY'),
    55,
    'CONCLUIDA',
    'Ferro-velho e sucata metalica',
    'Coleta de metal concluida.'
);

INSERT INTO COLETA (
    ID_COLETA,
    ID_PONTO_COLETA,
    DATA_SOLICITACAO,
    DATA_AGENDADA,
    DATA_COLETA,
    QUANTIDADE_COLETADA_KG,
    STATUS,
    DESTINO_FINAL,
    OBSERVACAO
)
VALUES (
    SEQ_COLETA.NEXTVAL,
    5,
    TO_DATE('09/09/2026', 'DD/MM/YYYY'),
    TO_DATE('10/09/2026', 'DD/MM/YYYY'),
    TO_DATE('10/09/2026', 'DD/MM/YYYY'),
    12,
    'CONCLUIDA',
    'Ponto de descarte de eletronicos licenciado',
    'Coleta de eletronicos concluida.'
);

INSERT INTO NOTIFICACAO (
    ID_NOTIFICACAO,
    ID_PONTO_COLETA,
    ID_COLETA,
    TIPO,
    TITULO,
    MENSAGEM,
    DATA_NOTIFICACAO,
    LIDA,
    PRIORIDADE
)
VALUES (
    SEQ_NOTIFICACAO.NEXTVAL,
    1,
    1,
    'COLETA_CONCLUIDA',
    'Coleta concluida',
    'A coleta de papel do ponto Ponto de Papel - Administrativo foi concluida.',
    TO_DATE('20/09/2026', 'DD/MM/YYYY'),
    'S',
    'MEDIA'
);

INSERT INTO NOTIFICACAO (
    ID_NOTIFICACAO,
    ID_PONTO_COLETA,
    ID_COLETA,
    TIPO,
    TITULO,
    MENSAGEM,
    DATA_NOTIFICACAO,
    LIDA,
    PRIORIDADE
)
VALUES (
    SEQ_NOTIFICACAO.NEXTVAL,
    2,
    2,
    'COLETA_CONCLUIDA',
    'Coleta concluida',
    'A coleta de plastico do ponto Ponto de Plastico - Refeitorio foi concluida.',
    TO_DATE('18/09/2026', 'DD/MM/YYYY'),
    'S',
    'MEDIA'
);

INSERT INTO NOTIFICACAO (
    ID_NOTIFICACAO,
    ID_PONTO_COLETA,
    ID_COLETA,
    TIPO,
    TITULO,
    MENSAGEM,
    DATA_NOTIFICACAO,
    LIDA,
    PRIORIDADE
)
VALUES (
    SEQ_NOTIFICACAO.NEXTVAL,
    5,
    5,
    'COLETA_CONCLUIDA',
    'Coleta concluida',
    'A coleta de eletronicos do ponto Ponto de Eletronicos - Tecnologia foi concluida.',
    TO_DATE('10/09/2026', 'DD/MM/YYYY'),
    'S',
    'MEDIA'
);

INSERT INTO NOTIFICACAO (
    ID_NOTIFICACAO,
    ID_PONTO_COLETA,
    ID_COLETA,
    TIPO,
    TITULO,
    MENSAGEM,
    DATA_NOTIFICACAO,
    LIDA,
    PRIORIDADE
)
VALUES (
    SEQ_NOTIFICACAO.NEXTVAL,
    3,
    3,
    'COLETA_CONCLUIDA',
    'Coleta concluida',
    'A coleta de vidro do ponto Ponto de Vidro - Copa foi concluida.',
    TO_DATE('15/09/2026', 'DD/MM/YYYY'),
    'S',
    'MEDIA'
);

INSERT INTO NOTIFICACAO (
    ID_NOTIFICACAO,
    ID_PONTO_COLETA,
    ID_COLETA,
    TIPO,
    TITULO,
    MENSAGEM,
    DATA_NOTIFICACAO,
    LIDA,
    PRIORIDADE
)
VALUES (
    SEQ_NOTIFICACAO.NEXTVAL,
    4,
    4,
    'COLETA_CONCLUIDA',
    'Coleta concluida',
    'A coleta de metal do ponto Ponto de Metal - Manutencao foi concluida.',
    TO_DATE('12/09/2026', 'DD/MM/YYYY'),
    'S',
    'MEDIA'
);

-- V3: usuarios admin / usuario
INSERT INTO USUARIO (ID_USUARIO, USERNAME, PASSWORD, ROLE, ATIVO)
VALUES (
    SEQ_USUARIO.NEXTVAL,
    'admin',
    '$2b$12$1HMtVrtMXGXBXGbyt3lhweD65MF6Qi2Lcq62Nj2qGwh6RLuL47jDK',
    'ADMIN',
    'S'
);

INSERT INTO USUARIO (ID_USUARIO, USERNAME, PASSWORD, ROLE, ATIVO)
VALUES (
    SEQ_USUARIO.NEXTVAL,
    'usuario',
    '$2b$12$P8Inmzmbu1qDCSFEMM43guTWlXCDU43osOi3BK5durkwh90n0FnpO',
    'USER',
    'S'
);

-- V4: coordenadas, EcoMoedas por kg e comercios
UPDATE PONTO_COLETA SET LATITUDE = -23.550520, LONGITUDE = -46.633308 WHERE ID_PONTO_COLETA = 1;

UPDATE PONTO_COLETA SET LATITUDE = -23.548500, LONGITUDE = -46.638800 WHERE ID_PONTO_COLETA = 2;

UPDATE PONTO_COLETA SET LATITUDE = -23.543900, LONGITUDE = -46.642500 WHERE ID_PONTO_COLETA = 3;

UPDATE PONTO_COLETA SET LATITUDE = -23.536900, LONGITUDE = -46.646000 WHERE ID_PONTO_COLETA = 4;

UPDATE PONTO_COLETA SET LATITUDE = -23.556800, LONGITUDE = -46.627900 WHERE ID_PONTO_COLETA = 5;

UPDATE TIPO_RESIDUO SET MOEDAS_POR_KG = 2 WHERE NOME = 'PAPEL';

UPDATE TIPO_RESIDUO SET MOEDAS_POR_KG = 5 WHERE NOME = 'PLASTICO';

UPDATE TIPO_RESIDUO SET MOEDAS_POR_KG = 1.5 WHERE NOME = 'VIDRO';

UPDATE TIPO_RESIDUO SET MOEDAS_POR_KG = 8 WHERE NOME = 'METAL';

INSERT INTO COMERCIO (ID_COMERCIO, NOME, CATEGORIA, DESCRICAO, ENDERECO, BAIRRO)
VALUES (SEQ_COMERCIO.NEXTVAL, 'Padaria Pão do Bairro', 'Padaria', 'Pães frescos e café da manhã.', 'Rua das Flores, 120', 'Centro');

INSERT INTO COMERCIO (ID_COMERCIO, NOME, CATEGORIA, DESCRICAO, ENDERECO, BAIRRO)
VALUES (SEQ_COMERCIO.NEXTVAL, 'Quitanda Terra Boa', 'Hortifruti', 'Frutas e verduras de produtores locais.', 'Avenida Principal, 310', 'Centro');

INSERT INTO COMERCIO (ID_COMERCIO, NOME, CATEGORIA, DESCRICAO, ENDERECO, BAIRRO)
VALUES (SEQ_COMERCIO.NEXTVAL, 'Mercadinho da Vila', 'Mercado', 'Itens do dia a dia perto de você.', 'Rua Industrial, 88', 'Centro');

INSERT INTO COMERCIO (ID_COMERCIO, NOME, CATEGORIA, DESCRICAO, ENDERECO, BAIRRO)
VALUES (SEQ_COMERCIO.NEXTVAL, 'Padaria São Jorge', 'Padaria', 'Salgados e bolos caseiros.', 'Rua das Flores, 540', 'Centro');

INSERT INTO COMERCIO (ID_COMERCIO, NOME, CATEGORIA, DESCRICAO, ENDERECO, BAIRRO)
VALUES (SEQ_COMERCIO.NEXTVAL, 'Barbearia do Largo', 'Serviços', 'Corte e barba com hora marcada.', 'Avenida Principal, 45', 'Centro');

-- V8: artesao e seu atelie (produtos ficam fora deste projeto)
INSERT INTO USUARIO (ID_USUARIO, USERNAME, PASSWORD, ROLE, ATIVO)
VALUES (SEQ_USUARIO.NEXTVAL, 'artesao',
        '$2a$10$/tyfroCq4fI9Uh/0MFQtV.v6XLp0sghjM67Tr5rm30vH7hRc9iisG', 'ARTESAO', 'S');

INSERT INTO PONTO_COLETA (
    ID_PONTO_COLETA, ID_TIPO_RESIDUO, NOME, DESCRICAO, ENDERECO, BAIRRO, CIDADE, ESTADO,
    CAPACIDADE_KG, QUANTIDADE_ATUAL_KG, PERCENTUAL_OCUPACAO, LIMITE_ALERTA_PERCENTUAL,
    STATUS, DATA_INSTALACAO, ATIVO, LATITUDE, LONGITUDE, ID_USUARIO_ARTESAO
)
SELECT SEQ_PONTO_COLETA.NEXTVAL, t.ID_TIPO_RESIDUO, 'Ateliê Garrafa Viva',
       'Ateliê que recebe garrafas PET para fazer vasos e luminárias.',
       'Rua das Flores, 300', 'Centro', 'Sao Paulo', 'SP',
       50, 0, 0, 80, 'DISPONIVEL', TRUNC(SYSDATE), 'S', -23.546200, -46.636100, u.ID_USUARIO
FROM TIPO_RESIDUO t, USUARIO u
WHERE t.NOME = 'PLASTICO' AND u.USERNAME = 'artesao';

-- V11: codigos de demonstracao ECO-4821, ECO-7310, ATL-0550
INSERT INTO ENTREGA_QR (ID_ENTREGA_QR, CODIGO, ID_PONTO_COLETA, ID_TIPO_RESIDUO, QUANTIDADE_KG, DATA_CRIACAO, DEMO)
SELECT SEQ_ENTREGA_QR.NEXTVAL, v.CODIGO, p.ID_PONTO_COLETA, t.ID_TIPO_RESIDUO, v.KG, SYSTIMESTAMP, 'S'
FROM (SELECT 'ECO-4821' AS CODIGO, 'PLASTICO' AS NOME, 3.00 AS KG FROM DUAL
      UNION ALL SELECT 'ECO-7310', 'METAL', 1.20 FROM DUAL) v
JOIN TIPO_RESIDUO t ON t.NOME = RTRIM(v.NOME) -- literais do UNION viram CHAR com espacos a direita
JOIN PONTO_COLETA p ON p.ID_PONTO_COLETA = (
    SELECT MIN(ID_PONTO_COLETA) FROM PONTO_COLETA
    WHERE ID_TIPO_RESIDUO = t.ID_TIPO_RESIDUO AND ID_USUARIO_ARTESAO IS NULL);

INSERT INTO ENTREGA_QR (ID_ENTREGA_QR, CODIGO, ID_PONTO_COLETA, ID_TIPO_RESIDUO, QUANTIDADE_KG, DATA_CRIACAO, DEMO)
SELECT SEQ_ENTREGA_QR.NEXTVAL, 'ATL-0550', p.ID_PONTO_COLETA, p.ID_TIPO_RESIDUO, 2.00, SYSTIMESTAMP, 'S'
FROM PONTO_COLETA p
WHERE p.ID_PONTO_COLETA = (SELECT MIN(ID_PONTO_COLETA) FROM PONTO_COLETA WHERE ID_USUARIO_ARTESAO IS NOT NULL);

END;
-- fim (o provider Oracle remove o ultimo ";" do comando; este comentario protege o END;)
