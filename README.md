### Головна сторінка додатка

### Переклад тексту

### Історія перекладів

### Сервер LibreTranslate на AWS EC2
Для виконання перекладу розгорнуто сервер LibreTranslate на віртуальній машині Amazon EC2. Сервіс запущено в Docker, а Nginx використовується як зворотний проксі.


### Налаштування підключення до сервісу перекладу
Застосунок ASP.NET Core надсилає HTTP POST-запити до LibreTranslate. Адреса сервісу задається в `appsettings.json` у параметрі `LibreTranslate:Endpoint`.


### Розгортання застосунку в AWS Elastic Beanstalk
Застосунок розгорнуто в AWS Elastic Beanstalk в оточенні `Task7Aws-env`. Використовується платформа .NET 10 на Amazon Linux 2023. Стан оточення — Green.

Посилання на застосунок: http://Task7Aws-env.eba-qecmppjq.eu-north-1.elasticbeanstalk.com

