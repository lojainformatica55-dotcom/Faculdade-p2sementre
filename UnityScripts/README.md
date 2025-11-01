# 🎮 Scripts Unity - Coleção Completa

Uma coleção de scripts C# prontos para usar em projetos Unity, organizados e documentados.

## 📁 Estrutura de Pastas

```
UnityScripts/
├── Scripts/
│   ├── Player/          # Scripts relacionados ao jogador
│   ├── Camera/          # Scripts de câmera
│   ├── Managers/        # Gerenciadores do jogo
│   ├── UI/              # Interface do usuário
│   └── Utilities/       # Utilitários e ferramentas
├── Prefabs/             # Prefabs (vazio - para você adicionar)
└── Scenes/              # Cenas (vazio - para você adicionar)
```

## 🚀 Scripts Disponíveis

### 👤 Player

#### **PlayerController.cs**
Controlador completo de movimento do jogador com suporte a:
- ✅ Movimento WASD
- ✅ Sprint (Shift)
- ✅ Pulo (Space)
- ✅ Rotação com mouse
- ✅ Detecção de chão
- ✅ Gravidade customizável

**Como usar:**
1. Adicione o script ao GameObject do jogador
2. Adicione um componente `CharacterController`
3. Configure os parâmetros no Inspector
4. (Opcional) Crie um GameObject vazio como filho para `Ground Check`

#### **HealthSystem.cs**
Sistema completo de vida com:
- ✅ Dano e cura
- ✅ Regeneração automática
- ✅ Invulnerabilidade temporária
- ✅ Eventos para UI e feedback
- ✅ Morte

**Como usar:**
1. Adicione ao GameObject que precisa de vida
2. Configure vida máxima e regeneração
3. Inscreva-se nos eventos para atualizar UI
4. Chame `TakeDamage()` ou `Heal()` conforme necessário

### 📷 Camera

#### **CameraFollow.cs**
Câmera suave de terceira pessoa com:
- ✅ Seguimento suave do alvo
- ✅ Zoom com scroll do mouse
- ✅ Rotação automática para olhar o alvo
- ✅ Offset configurável

**Como usar:**
1. Adicione à Main Camera
2. Arraste o GameObject do jogador para o campo `Target`
3. Ajuste o offset e velocidades no Inspector

### 🎯 Managers

#### **GameManager.cs**
Gerenciador principal usando padrão Singleton:
- ✅ Sistema de pontuação
- ✅ High score (salvo em PlayerPrefs)
- ✅ Pausa/Resume
- ✅ Gerenciamento de cenas
- ✅ Eventos para comunicação

**Como usar:**
1. Crie um GameObject vazio chamado "GameManager"
2. Adicione o script
3. Acesse de qualquer lugar com `GameManager.Instance`
4. Use métodos como `AddScore()`, `LoadScene()`, etc.

**Exemplo:**
```csharp
// Adicionar pontos
GameManager.Instance.AddScore(10);

// Pausar jogo
GameManager.Instance.TogglePause();

// Carregar próxima cena
GameManager.Instance.LoadNextScene();
```

### 🎨 UI

#### **UIManager.cs**
Gerenciador de interface com:
- ✅ Controle de painéis (Menu, Gameplay, Pause, Game Over)
- ✅ Atualização automática de textos
- ✅ Integração com GameManager
- ✅ Botões pré-configurados

**Como usar:**
1. Crie um GameObject vazio chamado "UIManager"
2. Adicione o script
3. Arraste os painéis e textos do Canvas para os campos
4. Conecte os botões aos métodos públicos

**Nota:** Requer TextMeshPro (instale via Package Manager)

### 🛠️ Utilities

#### **ObjectPooler.cs**
Sistema de Object Pooling para otimização:
- ✅ Reutilização de objetos
- ✅ Melhor performance
- ✅ Múltiplos pools
- ✅ Fácil configuração

**Como usar:**
1. Crie um GameObject vazio chamado "ObjectPooler"
2. Adicione o script
3. Configure os pools no Inspector (tag, prefab, tamanho)
4. Use `ObjectPooler.Instance.SpawnFromPool("tag", pos, rot)`

**Exemplo:**
```csharp
// Spawnar um projétil do pool
GameObject bullet = ObjectPooler.Instance.SpawnFromPool("Bullet", transform.position, transform.rotation);

// Retornar ao pool quando não precisar mais
ObjectPooler.Instance.ReturnToPool(bullet);
```

#### **Timer.cs**
Sistema de timer versátil:
- ✅ Contagem regressiva ou progressiva
- ✅ Eventos (Start, Stop, Complete, Tick)
- ✅ Formatação de tempo
- ✅ Pause/Resume

**Como usar:**
1. Adicione a qualquer GameObject
2. Configure duração e tipo (countdown/countup)
3. Chame `StartTimer()` para iniciar
4. Inscreva-se nos eventos para feedback

**Exemplo:**
```csharp
Timer timer = GetComponent<Timer>();
timer.OnTimerComplete += () => Debug.Log("Tempo acabou!");
timer.StartTimer();
```

#### **AudioManager.cs**
Gerenciador centralizado de áudio:
- ✅ Controle de música e SFX
- ✅ Volume separado (Master, Music, SFX)
- ✅ Sistema de sons nomeados
- ✅ Singleton para acesso global

**Como usar:**
1. Crie um GameObject vazio chamado "AudioManager"
2. Adicione o script
3. Configure os sons no Inspector (nome, clip, volume, pitch, loop)
4. Use `AudioManager.Instance.Play("nome")`

**Exemplo:**
```csharp
// Tocar efeito sonoro
AudioManager.Instance.Play("Jump");

// Tocar música de fundo
AudioManager.Instance.PlayMusic("BackgroundMusic");

// Ajustar volume
AudioManager.Instance.SetMasterVolume(0.8f);
```

## 📋 Requisitos

- **Unity 2020.3 ou superior**
- **TextMeshPro** (para UIManager) - Instale via Window > Package Manager
- **Input System** (opcional) - Os scripts usam o Input Manager clássico

## 🎓 Como Importar para seu Projeto

1. Copie a pasta `UnityScripts` para dentro da pasta `Assets` do seu projeto Unity
2. Os scripts estarão disponíveis para uso imediatamente
3. Siga as instruções de "Como usar" de cada script

## 💡 Dicas de Uso

### Configuração Básica de um Jogo

1. **Crie os Managers:**
   - GameObject vazio com `GameManager.cs`
   - GameObject vazio com `AudioManager.cs`
   - GameObject vazio com `UIManager.cs`

2. **Configure o Jogador:**
   - Adicione `PlayerController.cs` e `HealthSystem.cs`
   - Adicione `CharacterController` component
   - Configure a câmera com `CameraFollow.cs`

3. **Configure a UI:**
   - Crie Canvas com painéis (Menu, Gameplay, Pause, Game Over)
   - Adicione TextMeshPro para pontuação e timer
   - Conecte ao UIManager

4. **Adicione Áudio:**
   - Importe seus AudioClips
   - Configure no AudioManager
   - Chame os sons nos eventos apropriados

### Padrões Recomendados

- **Singleton:** GameManager, AudioManager, UIManager, ObjectPooler
- **Eventos:** Use eventos para comunicação entre sistemas
- **Object Pooling:** Use para projéteis, partículas, inimigos
- **Layers:** Configure layers para Ground Check no PlayerController

## 🔧 Customização

Todos os scripts são bem comentados e fáceis de modificar. Sinta-se livre para:
- Adicionar novos recursos
- Modificar valores padrão
- Estender funcionalidades
- Adaptar ao seu estilo de jogo

## 📝 Exemplos de Integração

### Exemplo 1: Sistema de Dano
```csharp
// No script do inimigo ou projétil
void OnTriggerEnter(Collider other)
{
    HealthSystem health = other.GetComponent<HealthSystem>();
    if (health != null)
    {
        health.TakeDamage(10f);
        AudioManager.Instance.Play("Hit");
    }
}
```

### Exemplo 2: Coletar Pontos
```csharp
void OnTriggerEnter(Collider other)
{
    if (other.CompareTag("Coin"))
    {
        GameManager.Instance.AddScore(1);
        AudioManager.Instance.Play("Coin");
        Destroy(other.gameObject);
    }
}
```

### Exemplo 3: Timer de Jogo
```csharp
void Start()
{
    Timer timer = GetComponent<Timer>();
    timer.OnTimerTick += (time) => UIManager.Instance.UpdateTimerDisplay(time);
    timer.OnTimerComplete += () => UIManager.Instance.ShowGameOver();
    timer.StartTimer();
}
```

## 🐛 Solução de Problemas

### PlayerController não se move
- ✅ Verifique se há um `CharacterController` no GameObject
- ✅ Confirme que o Input Manager está configurado (Edit > Project Settings > Input)

### Câmera não segue o jogador
- ✅ Verifique se o campo `Target` está preenchido
- ✅ Certifique-se de que o script está na Main Camera

### UI não atualiza
- ✅ Instale TextMeshPro via Package Manager
- ✅ Verifique se os campos de texto estão conectados no Inspector
- ✅ Confirme que o GameManager está na cena

### Áudio não toca
- ✅ Verifique se os AudioClips estão configurados no AudioManager
- ✅ Confirme que os nomes dos sons estão corretos
- ✅ Verifique o volume (Master, Music, SFX)

## 📚 Recursos Adicionais

- [Documentação Unity](https://docs.unity3d.com/)
- [Unity Learn](https://learn.unity.com/)
- [C# Programming Guide](https://docs.microsoft.com/en-us/dotnet/csharp/)

## 🎉 Pronto para Começar!

Agora você tem uma base sólida de scripts para começar seu projeto Unity. Boa sorte e divirta-se criando! 🚀

---

**Criado com ❤️ para desenvolvedores Unity**
