Feature: El usuario puede gestionar las armas

Scenario: EXITO_Ver el listado de armas con su rareza y clases
    Given existe el arma "Bastón de fuego" Épica que pueden usar "Mago" y "Chamán"
    When hago un GET a /api/v1/weapons
    Then debería recibir status 200
    And el arma "Bastón de fuego" debería mostrar la rareza "Épica" y las clases "Mago" y "Chamán" con su nombre

Scenario: EXITO_Ver las armas que puede usar una clase
    Given existe el arma "Daga oxidada" que pueden usar "Guerrero", "Arquero" y "Mago"
    And existe el arma "Bastón de fuego" que pueden usar "Mago" y "Chamán"
    And existe el arma "Excalibur" que solo puede usar "Guerrero"
    When hago un GET a /api/v1/weapons filtrando por la clase "Mago"
    Then debería recibir status 200
    And debería ver solo "Daga oxidada" y "Bastón de fuego"

Scenario: EXITO_Filtrar armas por nombre y rareza
    Given existen las armas "Espada corta" Común, "Espada rúnica" Épica y "Arco largo" Raro
    When hago un GET a /api/v1/weapons con name "Espada" y la rareza "Épica"
    Then debería recibir status 200
    And debería ver solo "Espada rúnica"

Scenario: EXITO_Listado paginado
    Given existen 15 armas
    When hago un GET a /api/v1/weapons con page 2 y pageSize 10
    Then debería recibir status 200
    And debería recibir 5 armas
    And totalCount debería ser 15

Scenario: EXITO_Ver un arma
    Given existe el arma "Excalibur" Legendaria que solo puede usar "Guerrero"
    When hago un GET a /api/v1/weapons/{id} de "Excalibur"
    Then debería recibir status 200
    And debería ver su precio, la rareza "Legendaria" y la clase "Guerrero" con sus nombres

Scenario: ERROR_Ver un arma que no existe
    When hago un GET a /api/v1/weapons/99999
    Then debería recibir status 404

Scenario: EXITO_Crear un arma para todas las clases
    Given existen las clases "Guerrero", "Arquero", "Chamán" y "Mago"
    And tengo datos para crear el arma "Daga oxidada" Común con precio 15.00 para todas esas clases
    When hago un POST a /api/v1/weapons
    Then debería recibir status 201
    And el arma "Daga oxidada" debería existir en la base de datos ligada a las 4 clases

Scenario: EXITO_Crear un arma legendaria para una clase
    Given existe la clase "Guerrero"
    And tengo datos para crear el arma "Excalibur" Legendaria con precio 9999.99 para "Guerrero"
    When hago un POST a /api/v1/weapons
    Then debería recibir status 201

Scenario: ERROR_Crear un arma legendaria para más de una clase
    Given existen las clases "Guerrero" y "Arquero"
    And tengo datos para crear el arma "Excalibur" Legendaria con precio 9999.99 para "Guerrero" y "Arquero"
    When hago un POST a /api/v1/weapons
    Then debería recibir status 422
    And debería recibir el error "La rareza Legendaria permite máximo 1 clase" en el campo "classes"

Scenario: ERROR_Crear un arma con precio fuera del rango de su rareza
    Given existe la clase "Guerrero"
    And tengo datos para crear el arma "Espada de madera" Común con precio 150.00 para "Guerrero"
    When hago un POST a /api/v1/weapons
    Then debería recibir status 422
    And debería recibir el error "El precio debe estar entre 1.00 y 100.00 para la rareza Común" en el campo "price"

Scenario: ERROR_Crear un arma con una rareza que no existe
    Given existe la clase "Guerrero"
    And tengo datos para crear el arma "Espada" con la rareza 99999 para "Guerrero"
    When hago un POST a /api/v1/weapons
    Then debería recibir status 422
    And debería recibir un error en el campo "rarityId"

Scenario: ERROR_Crear un arma sin clases
    Given tengo datos para crear el arma "Espada" Común con precio 10.00 sin clases
    When hago un POST a /api/v1/weapons
    Then debería recibir status 422
    And debería recibir un error en el campo "classes"

Scenario: ERROR_Crear un arma con una clase que no existe
    Given tengo datos para crear el arma "Espada" Común con precio 10.00 para la clase 99999
    When hago un POST a /api/v1/weapons
    Then debería recibir status 422
    And debería recibir un error en el campo "classes"

Scenario: ERROR_Crear un arma con nombre en uso
    Given existe el arma "Arco largo" que solo puede usar "Arquero"
    And tengo datos para crear el arma "Arco largo" Raro con precio 250.00 para "Arquero"
    When hago un POST a /api/v1/weapons
    Then debería recibir status 422
    And debería recibir el error "El nombre ya está en uso" en el campo "name"

Scenario: EXITO_Editar un arma, su rareza y sus clases
    Given existe el arma "Bastón de fuego" Épica que pueden usar "Mago" y "Chamán"
    And tengo datos para editarla como Rara con precio 400.00 solo para "Mago"
    When hago un PUT a /api/v1/weapons/{id} de "Bastón de fuego"
    Then debería recibir status 200
    And en la base de datos "Bastón de fuego" debería ser Rara, costar 400.00 y solo usarla "Mago"

Scenario: ERROR_Editar un arma a legendaria teniendo varias clases
    Given existe el arma "Bastón de fuego" Épica que pueden usar "Mago" y "Chamán"
    And tengo datos para editarla como Legendaria con precio 5000.00 sin cambiar sus clases
    When hago un PUT a /api/v1/weapons/{id} de "Bastón de fuego"
    Then debería recibir status 422
    And debería recibir un error en el campo "classes"
    And en la base de datos "Bastón de fuego" debería seguir siendo Épica

Scenario: EXITO_Eliminar un arma
    Given existe el arma "Arco largo" que solo puede usar "Arquero"
    When hago un DELETE a /api/v1/weapons/{id} de "Arco largo"
    Then debería recibir status 204
    And el arma "Arco largo" no debería existir en la base de datos
    And la clase "Arquero" debería seguir existiendo

Scenario: EXITO_Un arma eliminada queda inactiva y no aparece en el listado
    Given existe el arma "Arco largo" que solo puede usar "Arquero"
    And existe el arma "Excalibur" Legendaria que solo puede usar "Guerrero"
    And elimino el arma "Arco largo"
    When hago un GET a /api/v1/weapons
    Then debería recibir status 200
    And debería ver solo "Excalibur"
    And el arma "Arco largo" debería seguir en la base de datos como inactiva

Scenario: ERROR_Ver un arma eliminada
    Given existe el arma "Arco largo" que solo puede usar "Arquero"
    And elimino el arma "Arco largo"
    When hago un GET a /api/v1/weapons/{id} de "Arco largo"
    Then debería recibir status 404
    And debería recibir el error "El arma no existe"

Scenario: EXITO_Crear un arma con el nombre de un arma eliminada
    Given existe el arma "Arco largo" que solo puede usar "Arquero"
    And elimino el arma "Arco largo"
    And tengo datos para crear el arma "Arco largo" Raro con precio 250.00 para "Arquero"
    When hago un POST a /api/v1/weapons
    Then debería recibir status 201

Scenario: ERROR_Listado con una página inválida
    When hago un GET a /api/v1/weapons con page 0 y pageSize 10
    Then debería recibir status 422
    And debería recibir un error en el campo "page"
