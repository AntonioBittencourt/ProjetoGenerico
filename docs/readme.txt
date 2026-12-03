## Segurança de Senhas: Por que Hash é diferente de Criptografia?

Nesta API, as senhas dos usuários não são armazenadas em texto puro nem criptografadas — elas passam por um processo de **hashing** utilizando o `PasswordHasher<TUser>` do ecossistema .NET (baseado em PBKDF2 com *salt* aleatório).

A diferença fundamental entre **criptografia** e **hash** está na **reversibilidade**:

* **Criptografia (Reversível / Via de mão dupla):** Transforma um dado legível em um texto cifrado usando uma chave. Quem possuir a chave de descriptografia consegue reverter o processo e recuperar o dado original. É ideal para dados que precisam ser lidos novamente depois (como tráfego HTTPS ou documentos sigilosos), mas **inadequada para senhas**, pois, se a chave vazar ou um administrador mal-intencionado tiver acesso ao banco e à chave, todas as senhas dos usuários ficam expostas.
* **Hash (Irreversível / Via de mão única):** Aplica uma função matemática unidirecional sobre a senha, gerando uma assinatura de tamanho fixo (*digest*). **Não existe chave nem operação matemática para desfazê-lo** e voltar à senha original. Para autenticar um usuário, o sistema aplica o mesmo algoritmo na senha digitada no login e compara o hash gerado com o hash salvo no banco. Além disso, o uso de *salt* (um valor aleatório único por usuário) garante que duas pessoas com a mesma senha tenham hashes completamente diferentes, protegendo contra ataques de dicionário e *rainbow tables*.
