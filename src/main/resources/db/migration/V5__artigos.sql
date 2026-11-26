-- ============================================================
-- V5: Ideias de reaproveitamento - artigos ensinando a transformar
-- materiais reciclaveis em novos produtos (usuarios podem publicar)
-- ============================================================

CREATE SEQUENCE SEQ_ARTIGO START WITH 1 INCREMENT BY 1;
CREATE TABLE ARTIGO (
    ID_ARTIGO       NUMBER(19)          NOT NULL,
    TITULO          VARCHAR2(120 CHAR)    NOT NULL,
    MATERIAL        VARCHAR2(30 CHAR)     NOT NULL,
    CONTEUDO        CLOB              NOT NULL,
    AUTOR           VARCHAR2(50 CHAR)     NOT NULL,
    DATA_CRIACAO    TIMESTAMP       NOT NULL,
    CONSTRAINT PK_ARTIGO PRIMARY KEY (ID_ARTIGO)
);

INSERT INTO ARTIGO (ID_ARTIGO, TITULO, MATERIAL, CONTEUDO, AUTOR, DATA_CRIACAO) VALUES
(SEQ_ARTIGO.NEXTVAL, 'Bolsa com calça jeans velha', 'Tecido',
 'Material: 1 calça jeans, tesoura, linha e agulha (ou máquina).' || CHR(10) || CHR(10) || '1. Corte as pernas da calça logo abaixo do gancho.' || CHR(10) || '2. Vire do avesso e costure a barra inferior para fechar o fundo.' || CHR(10) || '3. Desvire: os bolsos da calça viram os bolsos da bolsa.' || CHR(10) || '4. Use uma das pernas cortadas para fazer a alça: corte uma tira de 8 cm, dobre ao meio e costure.' || CHR(10) || '5. Prenda a alça nas laterais por dentro, perto do cós.', 'EcoCiclo', CURRENT_TIMESTAMP);
INSERT INTO ARTIGO (ID_ARTIGO, TITULO, MATERIAL, CONTEUDO, AUTOR, DATA_CRIACAO) VALUES
(SEQ_ARTIGO.NEXTVAL, 'Horta vertical com garrafa PET', 'Plástico',
 'Material: garrafas PET de 2 L, tesoura, barbante, terra e mudas.' || CHR(10) || CHR(10) || '1. Lave as garrafas e retire os rótulos.' || CHR(10) || '2. Corte uma abertura retangular na lateral de cada garrafa, deitada.' || CHR(10) || '3. Faça 3 furos pequenos no lado de baixo para drenar a água.' || CHR(10) || '4. Passe o barbante pelo gargalo e pelo fundo e amarre as garrafas uma abaixo da outra.' || CHR(10) || '5. Coloque terra, plante as mudas e pendure em local com sol.', 'EcoCiclo', CURRENT_TIMESTAMP);
INSERT INTO ARTIGO (ID_ARTIGO, TITULO, MATERIAL, CONTEUDO, AUTOR, DATA_CRIACAO) VALUES
(SEQ_ARTIGO.NEXTVAL, 'Porta-lápis com lata de alumínio', 'Metal',
 'Material: latas limpas, lixa, tinta ou retalhos de tecido, cola.' || CHR(10) || CHR(10) || '1. Retire a tampa com abridor que não deixa borda cortante.' || CHR(10) || '2. Lixe a borda superior até ficar lisa.' || CHR(10) || '3. Pinte ou encape a lata com tecido ou papel colado.' || CHR(10) || '4. Cole 3 ou 4 latas lado a lado para criar um organizador de mesa.', 'EcoCiclo', CURRENT_TIMESTAMP);
INSERT INTO ARTIGO (ID_ARTIGO, TITULO, MATERIAL, CONTEUDO, AUTOR, DATA_CRIACAO) VALUES
(SEQ_ARTIGO.NEXTVAL, 'Luminária de pote de vidro', 'Vidro',
 'Material: pote de vidro com tampa, cordão de luz LED a pilha.' || CHR(10) || CHR(10) || '1. Lave o pote e retire o rótulo com água morna.' || CHR(10) || '2. Coloque o cordão de LED dentro, deixando a caixinha de pilhas na tampa.' || CHR(10) || '3. Para luz difusa, pinte o vidro por fora com cola branca e um pouco de tinta.' || CHR(10) || '4. Feche e use como luminária de mesa ou decoração.', 'EcoCiclo', CURRENT_TIMESTAMP);
INSERT INTO ARTIGO (ID_ARTIGO, TITULO, MATERIAL, CONTEUDO, AUTOR, DATA_CRIACAO) VALUES
(SEQ_ARTIGO.NEXTVAL, 'Caixa organizadora de papelão', 'Papel',
 'Material: caixa de papelão, papel de presente ou revista velha, cola, tesoura.' || CHR(10) || CHR(10) || '1. Corte a parte de cima da caixa na altura desejada.' || CHR(10) || '2. Reforce os cantos com fita.' || CHR(10) || '3. Encape por fora e por dentro com papel colado.' || CHR(10) || '4. Faça divisórias com tiras de papelão encaixadas em X.', 'EcoCiclo', CURRENT_TIMESTAMP);
INSERT INTO ARTIGO (ID_ARTIGO, TITULO, MATERIAL, CONTEUDO, AUTOR, DATA_CRIACAO) VALUES
(SEQ_ARTIGO.NEXTVAL, 'Prateleira com caixote de feira', 'Madeira',
 'Material: caixote de madeira, lixa, verniz ou tinta, parafusos e buchas.' || CHR(10) || CHR(10) || '1. Retire pregos soltos e lixe todas as farpas.' || CHR(10) || '2. Pinte ou passe verniz e deixe secar por 24 h.' || CHR(10) || '3. Fixe na parede com 2 parafusos e buchas pela tábua do fundo.' || CHR(10) || '4. Use deitado como nicho ou empilhe dois para formar uma estante.', 'EcoCiclo', CURRENT_TIMESTAMP);
