Feature: El usuario puede gestionar las clases

Scenario: EXITO_Ver el listado de clases
    Given existen las clases "Guerrero" y "Mago"
    When hago un GET a /api/v1/classes
    Then debería recibir status 200
    And debería ver las clases "Guerrero" y "Mago"

Scenario: EXITO_Ver una clase
    Given existe la clase "Guerrero"
    When hago un GET a /api/v1/classes/{id} de "Guerrero"
    Then debería recibir status 200
    And debería ver el nombre y la descripción de la clase

Scenario: ERROR_Ver una clase que no existe
    When hago un GET a /api/v1/classes/99999
    Then debería recibir status 404

Scenario: EXITO_Crear una clase
    Given tengo datos para crear una clase con nombre "Arquero"
    When hago un POST a /api/v1/classes
    Then debería recibir status 201
    And la clase "Arquero" debería existir en la base de datos

Scenario: ERROR_Crear una clase con nombre en uso
    Given existe la clase "Arquero"
    And tengo datos para crear una clase con nombre "Arquero"
    When hago un POST a /api/v1/classes
    Then debería recibir status 422
    And debería recibir el error "El nombre ya está en uso" en el campo "name"

Scenario: ERROR_Crear una clase sin nombre
    Given tengo datos para crear una clase sin nombre
    When hago un POST a /api/v1/classes
    Then debería recibir status 422
    And debería recibir un error en el campo "name"

Scenario: EXITO_Editar una clase
    Given existe la clase "Chaman"
    And tengo datos para editarla con nombre "Chamán"
    When hago un PUT a /api/v1/classes/{id} de "Chaman"
    Then debería recibir status 200
    And en la base de datos la clase debería llamarse "Chamán"

Scenario: ERROR_Editar una clase con nombre vacío
    Given existe la clase "Mago"
    And tengo datos para editarla con nombre vacío
    When hago un PUT a /api/v1/classes/{id} de "Mago"
    Then debería recibir status 422
    And debería recibir un error en el campo "name"
    And en la base de datos la clase debería seguir llamándose "Mago"

Scenario: EXITO_Eliminar una clase
    Given existe la clase "Bardo" sin armas
    When hago un DELETE a /api/v1/classes/{id} de "Bardo"
    Then debería recibir status 204
    And la clase "Bardo" no debería existir en la base de datos

Scenario: ERROR_Eliminar una clase con armas
    Given existe el arma "Arco largo" que solo puede usar la clase "Arquero"
    When hago un DELETE a /api/v1/classes/{id} de "Arquero"
    Then debería recibir status 422
    And la clase "Arquero" debería seguir existiendo en la base de datos

Scenario: EXITO_Eliminar una clase después de quitarle sus armas
    Given existe el arma "Daga oxidada" que pueden usar las clases "Guerrero" y "Bardo"
    And edito el arma "Daga oxidada" para que solo la use "Guerrero"
    When hago un DELETE a /api/v1/classes/{id} de "Bardo"
    Then debería recibir status 204

Scenario: EXITO_Eliminar una clase cuyas armas fueron dadas de baja
    Given existe el arma "Arco largo" que solo puede usar la clase "Arquero"
    And elimino el arma "Arco largo"
    When hago un DELETE a /api/v1/classes/{id} de "Arquero"
    Then debería recibir status 204
    And la clase "Arquero" no debería existir en la base de datos

Scenario: ERROR_Editar una clase que no existe
    Given tengo datos para crear una clase con nombre "Arquero"
    When hago un PUT a /api/v1/classes/99999
    Then debería recibir status 404
    And debería recibir el error "La clase no existe"
