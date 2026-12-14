Feature: Тестування Dogs API
  Перевірка ендпоінтів отримання списку порід та фото собак (dog.ceo)

Scenario: Отримання списку всіх порід собак
  When я надсилаю GET-запит до Dogs API на "/breeds/list/all"
  Then статус-код відповіді Dogs API має бути 200
  And поле status у відповіді має бути "success"

Scenario: Отримання випадкового фото собаки
  When я надсилаю GET-запит до Dogs API на "/breeds/image/random"
  Then статус-код відповіді Dogs API має бути 200
  And відповідь має містити посилання на зображення

Scenario: Запит неіснуючої породи (негативний тест)
  When я надсилаю GET-запит до Dogs API на "/breed/unknownbreed123/images"
  Then статус-код відповіді Dogs API має бути 404
  And поле status у відповіді має бути "error"