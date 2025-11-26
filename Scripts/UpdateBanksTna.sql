-- Script para actualizar TNA en bancos existentes
-- Ejecutar después de aplicar los cambios en el backend

-- Actualizar TNA basado en TEA existente (usando fórmula de conversión aproximada)
-- TNA = (1 + TEA)^(1/12) - 1) * 12 simplificado

UPDATE Banks SET AnnualRateTna = 0.0817 WHERE Name = 'BCP' AND AnnualRateTna IS NULL;
UPDATE Banks SET AnnualRateTna = 0.0854 WHERE Name = 'Interbank' AND AnnualRateTna IS NULL;
UPDATE Banks SET AnnualRateTna = 0.0880 WHERE Name = 'Scotiabank' AND AnnualRateTna IS NULL;
UPDATE Banks SET AnnualRateTna = 0.0836 WHERE Name = 'BBVA' AND AnnualRateTna IS NULL;
UPDATE Banks SET AnnualRateTna = 0.0909 WHERE Name = 'Pichincha' AND AnnualRateTna IS NULL;

-- Verificar los cambios
SELECT Id, Name, AnnualRateTea, AnnualRateTna FROM Banks;
