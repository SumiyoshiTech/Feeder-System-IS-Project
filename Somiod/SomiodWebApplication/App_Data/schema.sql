-- 1. Tabela de Aplicações (Nível 1)
CREATE TABLE Applications (
    id INT PRIMARY KEY IDENTITY(1,1),
    resource_name VARCHAR(255) UNIQUE NOT NULL, -- Obrigatório 
    creation_datetime DATETIME DEFAULT GETDATE() -- Formato ISO 
);

-- 2. Tabela de Containers (Nível 2)
CREATE TABLE Containers (
    id INT PRIMARY KEY IDENTITY(1,1),
    resource_name VARCHAR(255) NOT NULL, 
    parent_id INT NOT NULL, -- Relaciona com Application 
    creation_datetime DATETIME DEFAULT GETDATE(), -- 
    CONSTRAINT FK_Container_App FOREIGN KEY (parent_id) REFERENCES Applications(id) ON DELETE CASCADE,
    CONSTRAINT UQ_Container_Name UNIQUE (resource_name, parent_id) -- Nome único dentro do pai [cite: 50]
);

-- 3. Tabela de Content-Instances (Nível 3)
CREATE TABLE ContentInstances (
    id INT PRIMARY KEY IDENTITY(1,1),
    resource_name VARCHAR(255) NOT NULL UNIQUE, 
    content_type VARCHAR(100) NOT NULL, -- Ex: application/json 
    content TEXT NOT NULL, -- O dado real 
    parent_id INT NOT NULL, -- Relaciona com Container 
    creation_datetime DATETIME DEFAULT GETDATE(), -- 
    CONSTRAINT FK_CI_Container FOREIGN KEY (parent_id) REFERENCES Containers(id) ON DELETE CASCADE
);

-- 4. Tabela de Subscriptions (Nível 3)
CREATE TABLE Subscriptions (
    id INT PRIMARY KEY IDENTITY(1,1),
    resource_name VARCHAR(255) NOT NULL UNIQUE, -- 
    evt INT NOT NULL CHECK (evt IN (1, 2)), -- 1=Criação, 2=Eliminação 
    endpoint VARCHAR(500) NOT NULL, -- URL ou MQTT broker 
    parent_id INT NOT NULL, -- Relaciona com Container 
    creation_datetime DATETIME DEFAULT GETDATE(), -- 
    CONSTRAINT FK_Sub_Container FOREIGN KEY (parent_id) REFERENCES Containers(id) ON DELETE CASCADE
);