## Segurança de Senhas: Por que Hash é diferente de Criptografia?

Nesta API, as senhas dos usuários não são armazenadas em texto puro nem criptografadas — elas passam por um processo de **hashing** utilizando o `PasswordHasher<TUser>` do ecossistema .NET (baseado em PBKDF2 com *salt* aleatório).

A diferença fundamental entre **criptografia** e **hash** está na **reversibilidade**:

* **Criptografia (Reversível / Via de mão dupla):** Transforma um dado legível em um texto cifrado usando uma chave. Quem possuir a chave de descriptografia consegue reverter o processo e recuperar o dado original. É ideal para dados que precisam ser lidos novamente depois (como tráfego HTTPS ou documentos sigilosos), mas **inadequada para senhas**, pois, se a chave vazar ou um administrador mal-intencionado tiver acesso ao banco e à chave, todas as senhas dos usuários ficam expostas.
* **Hash (Irreversível / Via de mão única):** Aplica uma função matemática unidirecional sobre a senha, gerando uma assinatura de tamanho fixo (*digest*). **Não existe chave nem operação matemática para desfazê-lo** e voltar à senha original. Para autenticar um usuário, o sistema aplica o mesmo algoritmo na senha digitada no login e compara o hash gerado com o hash salvo no banco. Além disso, o uso de *salt* (um valor aleatório único por usuário) garante que duas pessoas com a mesma senha tenham hashes completamente diferentes, protegendo contra ataques de dicionário e *rainbow tables*.


## Armazenamento em Memória e Concorrência

Esta aplicação utiliza armazenamento **volátil em memória** por meio de um `ConcurrentDictionary<Guid, UsuarioInterno>` aliado a sincronização explícita (`lock`) nas operações de escrita:

* **Persistência Volátil:** Como os dados residem exclusivamente na memória RAM do processo da aplicação, **todos os usuários cadastrados serão perdidos sempre que o servidor for reiniciado ou encerrado**.
* **Segurança em Requisições Concorrentes:** O uso de `ConcurrentDictionary` garante leituras simultâneas seguras (*thread-safe*), enquanto o bloqueio (`lock`) nas operações de criação (`POST`), atualização (`PUT`) e desativação (`PATCH`) assegura atomicidade ao validar a regra de **e-mail único**, evitando condições de corrida (*race conditions*) caso duas requisições tentem cadastrar o mesmo e-mail simultaneamente (retornando `409 Conflict`).
* **Execução Síncrona:** Como todas as operações de leitura e escrita ocorrem diretamente na memória RAM sem acesso a banco de dados ou disco, os endpoints foram implementados de forma síncrona, evitando o uso artificial de `async/await`.
