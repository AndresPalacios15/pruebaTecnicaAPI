Feature: El usuario puede consultar las rarezas

Scenario: EXITO_Ver el catálogo de rarezas
    When hago un GET a /api/v1/rarities
    Then debería recibir status 200
    And debería ver las rarezas "Común", "Rara", "Épica" y "Legendaria" con su precio mínimo, precio máximo y máximo de clases
    And la rareza "Legendaria" debería tener máximo 1 clase
