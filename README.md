<a id="chinese"></a>

# HSSQoL — 大海贼探险物语DX 便利性 Mod

**中文** | [English](#english)

HSSQoL 是 Kairosoft《大海贼探险物语DX》（High Sea Saga DX，Steam / Windows 版）的便利性（QoL）Mod，基于 BepInEx 6 运行，不修改任何游戏文件。功能分为三类：

### 一、原版问题修复

修正游戏本身的 Bug 和 PC 版缺失的功能，不改变游戏规则。

- **[转职后装回技能](#转职后装回技能)**：装备的其他职业技能（比如忍者的技能）在转职后不再丢失。游戏自己的转职和转职满级都有效。
- **[修复「节约心」](#修复节约心)**：怪盗的技能「节约心」在原版里完全没有效果，修复后按技能说明有几率免除设施使用费。
- **[迷宫战斗阵型显示](#迷宫战斗阵型显示)**：每排 4 人时，每排最下面一人不再被画面截掉。
- **[回到标题](#回到标题)**：在主菜单「系统」页旁补上 PC 版缺少的「回到标题」按钮。

### 二、便利性改进

省去重复操作，结果与手动操作完全相同。

- **[强化满级](#强化满级)**：自动挑选食物，一键将角色的当前职业升到满级。
- **[转职满级](#转职满级)**：在转职页面一键转到下一个未通关的职业，并升到满级。
- **[连续转职](#连续转职)**：在转职页面反复执行转职满级，直到没有可转的职业或全部职业通关。
- **[队伍连续转职](#队伍连续转职)**：在 F8 面板一键对所有战斗队伍成员依次执行连续转职，强化道具或勋章不够时停下，并在面板里列出每人通关了几个职业。
- **[批量出售](#批量出售)**：在港口商店一键卖出多余的装备、食物和药。
- **[全部出售（蛋）](#全部出售蛋)**：在怪物牧场一键卖掉仓库里的所有蛋。
- **[投入所有相性相符](#投入所有相性相符)**：在锻造页面一键用所有契合（同种类、同重量，经验 150%）的装备把装备锻造到满级。
- **[跳过迷宫结算](#跳过迷宫结算)**：按 F3 开关，迷宫通关后的横幅、宝箱展示、经验结算、俘虏选择和迷宫内对话一闪而过。
- **[跳过职业通关动画](#跳过职业通关动画)**：按 F4 开关，职业升到满级时弹出的职业通关窗口一闪而过，连续转职满级时不用一个个点。
- **[道具快捷键](#道具快捷键)**：探索队伍战斗中按 3 / 4 / 5 直接使用回复药，SP 药、光环之药、速度之药也可设键。
- **[资金流水](#资金流水)**：按 F7 查看钱从哪里来、花到哪里去，按来源（商店、战斗、各个设施的使用费等）统计。
- **[船舱布局设计器](#船舱布局设计器)**：按 F9 导出船舱数据和布局供[网页版的规划工具](https://ruoanji.github.io/HSSQoL/designer/designer.html)加载。
- **[鼠标滚轮](#其他)**：在列表中用滚轮上下移动。

### 三、危险区：可能被视为作弊

这些功能改变游戏时间或船员的行为规则，或者让游戏无人值守地自己玩，会明显改变游戏的节奏和难度。想保持原版体验就不要打开。除连续探索的按钮外，默认都是关闭的。

- **[游戏加速](#游戏加速)**：按 F2 开关，倍率可自由设置。游戏读到的时间（包括系统日期）会走得更快。
- **[连续探索](#连续探索)**：在迷宫出发页面一键反复打同一个迷宫，直到体力用完，期间无需操作。
- **[满仓自动转职](#满仓自动转职)**：按 F5 开关。强化道具达到持有上限时，自动对一名战斗队伍成员执行转职满级（队员轮流；均衡模式下勋章职业优先给累计精通最少的队员），不用自己动手就会消耗知识（均衡模式下还会消耗勋章）。
- **[船员只做勾选的活动](#船员只做勾选的活动)**：船员只做活动设置里勾选的活动，原版里勾选只是“优先做”（在配置文件里打开）。
- **[战斗队伍成员不去收获设施](#战斗队伍成员不去收获设施)**：编入战斗队伍的船员不去农田、植树厂和牧场（在配置文件里打开）。

## 安装

### 第一步：安装 BepInEx 6（IL2CPP 版）

本游戏使用 Unity 的 **IL2CPP** 方式编译，不是 Mono。稳定版 BepInEx 5 只支持 Mono，所以必须使用 **BepInEx 6 的 IL2CPP 版本**。BepInEx 6 目前仍是预发布版本，要从 bleeding edge 构建页面下载。

1. 打开 <https://builds.bepinex.dev/projects/bepinex_be>，下载文件名形如 `BepInEx-Unity.IL2CPP-win-x86-6.0.0-be.<编号>+<哈希>.zip` 的压缩包。
   - 必须选 **`Unity.IL2CPP`**（不是 `Unity.Mono`）。
   - 必须选 **`win-x86`**（游戏是 32 位的，x64 版无法加载）。
   - 已测试版本：**6.0.0-be.793**。更新的 be 版本通常也能用。
2. 打开游戏根目录：在 Steam 里右键游戏 → 管理 → 浏览本地文件（即 `KairoGames.exe` 所在的文件夹）。
3. 把压缩包里的全部内容解压到这个文件夹。完成后，`KairoGames.exe` 旁边应该有 `BepInEx\`、`dotnet\`、`winhttp.dll` 和 `doorstop_config.ini`。
4. 启动一次游戏。第一次启动会**比较慢**（可能要一两分钟），因为 BepInEx 需要联网下载 Unity 基础库，并生成 `BepInEx\interop`。出现标题画面后就可以关闭游戏。
5. 打开 `BepInEx\LogOutput.log`，如果能找到 `Chainloader startup complete`，就说明 BepInEx 已经正常工作。

### 第二步：安装本 Mod

1. 获取 `HSSQoL.dll`：从 [Releases](https://github.com/RuoanJi/HSSQoL/releases) 下载，或按下方「编译」自行编译。
2. 把它放到 `BepInEx\plugins\`（没有这个文件夹就新建一个）。
3. 启动游戏，读取存档后即可使用。第一次运行会生成配置文件 `BepInEx\config\hssqol.cfg`，修改配置后需要重启游戏才会生效。

**卸载**：删除 `BepInEx\plugins\HSSQoL.dll`。要完全移除 BepInEx，再删除游戏根目录下的 `winhttp.dll`（删掉它 BepInEx 就不会再加载）。

## 一、原版问题修复

修正游戏本身的 Bug 和 PC 版缺失的功能。

### 转职后装回技能

当前职业自带的技能不能再装进技能栏（当这个职业时本来就有）。所以转到某个职业时，如果技能栏里装着这个职业的技能，游戏会把它卸下并记住，等转到下一个职业时再装回去。

问题是游戏只在**下一个职业的技能还没学会**时才装回。职业通关后它的技能就算学会了，反复通关职业时几乎每个职业都已学会，于是技能一转走就再也装不回来。例如：装着忍者的技能转成忍者，通关后转到别的职业，忍者的技能就没了。

Mod 在**每次转职后**都把游戏记住的那个技能装回去：

- **两种转职都有效**：游戏自己在转职页面选职业并确认的转职，以及「转职满级」按钮。
- **不限职业**：装回的是游戏为每个角色各自记住的技能，任何职业的技能都一样，不只是忍者。
- **按游戏规则检查**：技能已经装着、是新职业自带的技能、或者技能栏放不下时不装（放不下时会写进日志）。
- **只记一个技能**：和游戏一样，每个角色只记最近被卸下的一个。如果自己卸下了这个技能，下次转职时它也会被装回去。
- **不另存数据**：用的是游戏存档里本来就有的数据，Mod 不在存档或配置里另存任何东西。

设置：`[JobSwitch]` 的 `RestoreSkill`（默认 true），关闭后恢复游戏原本的行为。

### 修复「节约心」

**这是游戏本身的 Bug，本功能用来修复它。** 怪盗的职业技能「节约心」（日文 節約の心）的说明是“高几率节约船内设施的使用费”，但在原版游戏里它**完全没有效果**：船员使用设施时，游戏确实检查了技能、也掷了几率，却把结果丢掉，照样收全额费用。

打开 `[ThriftFix] Enabled` 后（默认打开），装备了「节约心」的船员每次使用船内设施时，有技能自己的几率（60%）免费，不扣金币或解析点。

- 只看正在使用设施的那名船员是否装备了该技能，其他船员不受影响。
- 设施菜单里显示的价格不变，只是实际付款时可能免费。
- 想要原版（有 Bug 的）行为：在 `BepInEx\config\hssqol.cfg` 的 `[ThriftFix]` 下把 `Enabled` 改为 `false`，然后重启游戏。

| 设置 | 默认 | 说明 |
|---|---|---|
| `Enabled` | true | 修复「节约心」技能无效的 Bug |

### 迷宫战斗阵型显示

战斗线数升到 4 后（阵型编辑里每排 4 个位置），迷宫战斗中每排最下面的那个人（敌人也一样）会被画到下方战斗栏外面，看起来像少了人。他们其实仍在战斗，只是看不到。

本 Mod 在迷宫战斗里把每排的 4 个位置收紧，让最下面的位置也落在战斗栏内：

- **战斗栏本身不变**：大小和位置都和原来一样，只调整栏内每个人站的位置。
- **从下往上收紧**：最下面的位置上移最多，越往上移得越少，最上面的几乎不动。所以最上面一排略微压到血条，这在游戏原本的布局里就已经如此。
- 左右位置不变，敌人一侧同样处理。
- 只在每排 4 人的迷宫战斗中生效，其他战斗保持游戏原样。
- **只影响显示**：谁站在第几排、能不能攻击，都和原来完全一样。

| 位置（画面上） | 游戏原本 | 本 Mod | 上移 |
|---|---|---|---|
| 最下 | 83 | 67 | 16 |
| 下数第 2 | 65 | 54 | 11 |
| 下数第 3 | 47 | 41 | 6 |
| 最上 | 29 | 28 | 1 |

数值是游戏的战斗坐标，越小越靠上。最上面的位置 = `BottomY − 3 × SlotSpacing`。

可在 `[FormationFit]` 中设置（重启游戏后生效）：

| 设置 | 默认 | 说明 |
|---|---|---|
| `Enabled` | true | 是否收紧阵型 |
| `BottomY` | 67 | 每排最下面位置的高度，越小越靠上（游戏每排 4 人时用 83，每排 3 人时用 67） |
| `SlotSpacing` | 13 | 同一排相邻位置的间距（游戏每排 4 人时用 18）。改成 12 可让最上面一排离血条远一点 |

### 回到标题

PC 版主菜单的「系统」页里没有「回到标题」这一项，但游戏里回到标题的流程仍然存在。Mod 在「系统」页旁边加一个 **回到标题** 按钮，点一下就回到标题画面，可以换读其他存档，不用退出游戏。

- **回到标题不会存档**，请先存档。
- 只在主菜单打开「系统」页时显示。

| 设置（`[GoTitle]`） | 默认 | 说明 |
|---|---|---|
| `Enabled` | true | 是否显示回到标题按钮 |
| `SystemTab` | 0 | 「系统」页的内部编号，一般不用改 |

## 二、便利性改进

省去重复操作。每个功能都走游戏自己的流程，结果与手动操作完全相同。

### 强化满级

![强化满级按钮](docs/feed-button.png)

在角色菜单里，「强化」右边会多出一个圆形的 **强化满级** 按钮（原来的「团队强化」往右移了一格）。点一下，Mod 就会给这个角色喂食物，直到当前职业升到满级，然后像游戏自己的强化流程一样，发放职业通关奖励（「转职」旁的星星 +1）。

这个按钮出现在三个地方：

- 船员列表 → 点选角色
- 主菜单 → 战斗编队 → 点选编队里的角色
- 转职页面：底部「确定」和「道具」之间（右边是「转职满级」，见下文）

升到满级时，会弹出游戏自己的职业通关窗口（职业通关动画）。关闭窗口时，由游戏发放职业通关奖励，和游戏自己的流程完全一样。可用 `JobClearWindow` 关闭窗口、改为直接发放。

#### 怎么挑食物

游戏自带的批量喂食会把选中的数量全部吃掉，哪怕早就满级了也一样，多出来的经验全部浪费。强化满级会一口一口地喂，每一口之前都重新计算：

1. **还差多少经验**：当前职业满级所需经验 − 现有经验。
2. **每种食物大约给多少经验**：同一种食物每次给的经验是随机的（例如「新鲜蔬菜」约 78–88），所以 Mod 会先取样算出平均值。
3. **先拿能力加成**：只考虑不会让经验溢出的食物。如果其中有食物还能提升某项能力（没到这种食物的上限），就选「每点经验带来的预期能力加成」最高的那种。每种食物只提升一项能力，每口只加 0–1 或 0–2 点，而升满一个职业的经验有限，所以经验小的食物能吃更多口、拿到更多加成，稀有的大份料理也自然不会被用掉。某项能力到达上限后，就换成提升另一项能力的食物。可用 `PrioritizeStats` 关闭这一步。
4. **再追求经验效率：优先吃库存最多的**：在「平均经验不超过剩余需求」的食物里，选**库存最多**的那种（数量相同就选经验小的）。这样不会动用稀有的高级料理，各种食物的库存也会被慢慢拉平。这不是贪心地挑经验最高的。
5. **最后一口尽量少浪费**：如果所有食物都会超出剩余需求，就吃经验**最小**的那种。所以溢出的经验最多只有一小口。

实测两个角色从 Lv 12–13 升到 Lv 35，各吃了约 100 口，溢出的经验只有几十点。

#### 和游戏自己的强化完全一致

每一口都严格按照游戏自身强化的规则处理（直接读取游戏代码得出，并与游戏自己的强化窗口逐项对比验证）：

- **能力加成**：每种食物对每项能力有一个随机范围。加成有上限，上限按食物等级而定：(等级 + 1) × 10，即 10 / 20 / 30 / 40。比较的是角色这项能力的累计加成（包括职业通关奖励），达到上限后这种食物就不再提升这项能力。
- **经验值**：与游戏一样分段加入，所以达到满级时的处理也与游戏相同。
- **职业通关**：发放职业通关奖励；所有职业都通关后，按游戏规则重置已通关职业列表。

如果食物不够升到满级，Mod 会吃完所有允许使用的食物，然后停在差一点满级的位置，不会发放职业通关奖励。

打开 `[Debug] VerboseLog` 后，每一口都会记录在 `BepInEx\LogOutput.log` 里（`[autofeed]` 开头）：吃了什么、经验和等级前后的变化、库存的变化。

可在 `BepInEx\config\hssqol.cfg` 的 `[AutoFeed]` 中设置：

| 设置 | 默认 | 说明 |
|---|---|---|
| `KeepAtLeast` | 0 | 每种食物至少保留这么多个 |
| `ExcludeIds` | 空 | 永不使用的食物 ID，用逗号分隔，例如 `22,23`。每次喂食开始时，日志会列出所有食物的 ID |
| `MaxBites` | 3000 | 每次最多喂几口（安全上限） |
| `PrioritizeStats` | true | 先选还能提升能力的食物（见第 3 步） |
| `StatFoodMaxTier` | 3 | 为了能力加成最多动用到哪个等级的食物（0–3），调低可保留稀有料理 |
| `JobClearWindow` | true | 升满时弹出游戏自己的职业通关窗口；设为 false 则直接发放奖励 |
| `ButtonConfirm` | false | 设为 true 时需要点两次：第一次预览，第二次喂食 |
| `Method` | Direct | `Direct`：瞬间完成，没有动画。`Game`：改用游戏自己的团队强化窗口，每种食物弹出一次升级动画 |

### 转职满级

转职页面底部，「强化满级」右边还有一个 **转职满级** 按钮。当前职业已满级时点一下，Mod 会：

1. 从职业列表的第一个开始往后找，选出第一个**还没通关**、并且**现在就能转**的职业（是否能转用的是游戏自己的判断：知识等级、已通关职业数量、勋章）；
2. 转到这个职业，步骤和游戏自己按「确定」转职完全一样；
3. 接着自动「强化满级」。

注意：

- 和游戏自己的转职一样，**转职会扣掉所需的知识等级**。
- 需要消耗勋章的职业默认会跳过，不会偷偷花掉勋章。想包含它们，把 `[JobSwitch]` 的 `AllowMedalJobs` 设为 true。
- 当前职业没到满级时不做任何事。如果已经满级但还没领取职业通关奖励，会先弹出职业通关窗口，关闭后再按一次即可。
- 不显示游戏的转职确认框和「转职完成」画面。
- 转职后会自动装回之前被游戏卸下的职业技能，见下文「转职后装回技能」。

| 设置（`[JobSwitch]`） | 默认 | 说明 |
|---|---|---|
| `Enabled` | true | 是否显示转职满级按钮 |
| `ChainButton` | true | 是否显示连续转职按钮（见下文） |
| `AllowMedalJobs` | false | 是否也选择需要勋章的职业（会消耗勋章） |
| `RestoreSkill` | true | 每次转职后装回游戏卸下的那个职业技能 |

### 连续转职

转职页面底部「道具」右边的 **连续转职** 按钮会一次又一次地执行「转职满级」，直到出现以下情况之一才停下：

- 没有**现在就能转**的未通关职业了（通常是知识等级不够）；
- 这个角色把全部职业都通关了（本轮结束，游戏会清空通关列表）；
- 食物不够，新职业没能升到满级；
- 离开了转职页面，或者再按一次连续转职。

每一步之间会等游戏的窗口（职业通关窗口、Method = Game 时的强化窗口）关闭后再继续。打开「跳过职业通关动画」（F4）后这些窗口会自动关闭，整个过程无需操作；没打开时每个窗口点掉后会自动继续。结束时会弹出游戏自己的对话框，显示停止原因、这次一共通关了几个职业，以及通关了哪些职业。

全部通关后如果角色还有剩余的知识，可以再按一次开始新一轮。

#### 队伍连续转职

F8 面板右上角的 **队伍连续转职** 按钮按队伍、按位置依次对每个战斗队伍成员执行连续转职，不打开任何页面或窗口（职业通关奖励直接发放）。当前职业没满级的会先强化满级。

- 一名队员没有可转的职业（知识不够）或全部职业都通关后，换下一名队员；
- 强化道具不够把新职业升到满级时，整个过程停下（转职前就估算，不会把队员留在低等级的新职业上）；
- 开启了 `AllowMedalJobs`（或使用均衡模式）且勋章不够转某个职业时，整个过程停下。

结束后面板的「转职记录」里会列出每名队员这次精通了几个职业及累计精通次数，没有精通新职业的队员合并为一行；中途停下时会注明原因（强化道具不足、勋章不足）。

**均衡模式**（`[PartyChain] Mode = Balance`，按钮变为 **队伍均衡转职**）：适合勋章而不是知识成为瓶颈的时候。

1. 每名队员先精通所有不需要勋章的职业；
2. 然后勋章职业优先给累计精通次数最少的队员（游戏存档里本来就有的累计次数，每精通一个职业 +1），每次一个职业，再顺带精通因此解锁的免勋章职业；
3. 比最少的队员多出 `ToleranceRounds`（默认 1）轮以上的队员原地等待，直到其他人追上（一轮 = 精通全部职业一次）。知识不够、暂时转不了的队员会被跳过。

均衡模式会消耗勋章，与 `AllowMedalJobs` 设置无关。

这个设置同样适用于 **[满仓自动转职](#满仓自动转职)**（F5，见下文「危险区」）：均衡模式下，强化道具满仓时先找有免勋章职业可转的队员（队员轮流）；都没有时，才给累计精通次数最少的队员（不超过最少者 + `ToleranceRounds` 轮）转勋章职业。

需要先关闭游戏窗口。正在探索的队伍也会照常转职。

### 批量出售

在港口商店（武器店、防具店、道具店）的「出售」页面，右下角「返回」上方会多出一个 **批量出售** 按钮。点一下就会直接卖出多余的库存（没有确认框）：

1. 持有上限低于 100 时不做任何事（道具和装备共用同一个上限）。
2. 某样东西的持有数超过上限的 50% 时，卖到只剩 30 个。
3. 只卖这几类：**所有装备**（武器、盾、头、身体、饰品）、**强化食物**、**回复 HP / SP 的药**。其他东西一律不卖：素材、改变蛋颜色的道具、知识书、星级提升道具、其他药、转职道具等。
4. 角色身上穿着的装备不算在库存里，不会被卖掉。

卖出的价格和数量变化和游戏自己的出售完全一样。

| 设置（`[AutoSell]`） | 默认 | 说明 |
|---|---|---|
| `Enabled` | true | 是否显示批量出售按钮 |
| `ThresholdPercent` | 50 | 持有数超过上限的百分之多少才卖 |
| `Keep` | 30 | 每样保留多少个 |
| `MinCap` | 100 | 持有上限低于这个值时不卖 |
| `ExcludeIds` | （空） | 永远不卖的东西，逗号分隔：游戏里显示的名字，或 `e:<id>`（装备）/ `i:<id>`（道具） |
| `ButtonX` / `ButtonY` | 260 / 199 | 按钮位置 |

### 全部出售（蛋）

在港口的怪物牧场选菜单第一项，打开「选择想要出售的蛋」列表后，左下角「切换」上方会多出一个 **全部出售** 按钮。点一下就会卖掉列表里的所有蛋（没有确认框），然后弹窗显示卖了几个蛋、得到多少钱。

每个蛋的卖法和游戏自己一个个卖完全一样：按蛋的价格加钱，并把蛋从它所在的仓库里移除。

| 设置（`[EggSell]`） | 默认 | 说明 |
|---|---|---|
| `Enabled` | true | 是否显示全部出售按钮 |
| `Line1` / `Line2` | 全部 / 出售 | 按钮上的文字 |
| `ButtonX3` / `ButtonY3` | -36 / 157 | 按钮位置 |

### 投入所有相性相符

在锻造页面选好要强化的装备后，素材选择页面右下角「返回」上方会多出一个 **投入所有相性相符** 按钮。点一下会弹出确认框，显示要投入的装备总数、总花费和预计等级；选「是」后直接完成锻造，不用一次次放素材、点「合成」：

1. 只投入和要强化的装备**契合**（同种类、同重量，经验 150%，列表上显示 ○）的装备。头部、身体和饰品在游戏里属于同一种类，盾和拳也属于同一种类，所以重量相同就算契合。
2. 每样装备至少保留 10 个（不算正在强化的那一件）。
3. 每金币经验最高的先投入。
4. 升到满级就停下；最后一次只放刚好够满级的数量，不会浪费。钱不够下一次锻造时也会停下。
5. 内部按游戏的方式一次次锻造（每次最多放素材格子数那么多），每次的价格、扣钱、消耗素材和经验都和手动「合成」完全一样。完成后回到选择装备的列表。

| 设置（`[SmithFeed]`） | 默认 | 说明 |
|---|---|---|
| `Enabled` | true | 是否显示按钮 |
| `Keep` | 10 | 每样装备保留多少个 |
| `StopAtMaxLevel` | true | 最后一次只放刚好够满级的素材 |
| `Confirm` | true | 锻造前弹出确认框 |
| `ButtonX` / `ButtonY` | 272 / 172 | 按钮位置 |

### 跳过迷宫结算

按 **F3** 开启或关闭（会记住上次的设置）。开启时右上角会显示 `⏭ 跳过结算`。开启后：

- 迷宫通关的横幅、逐个宝箱的展示、队伍经验结算和"点击继续"都会自动快速走完。
- 抓到的俘虏全部直接关进牢房（等同于游戏里的"全部收监"并选"是"），不弹列表和确认框。牢房满了时，多出的俘虏按游戏规则放到甲板上。
- 迷宫里的对话（比如 Boss 战前的对话）自动跳过。迷宫外的对话不受影响。

怪物进化等弹出窗口仍需手动点击。职业通关窗口由 F4（见下一节）控制。

这里没有跳过任何游戏逻辑：Mod 只是替你按确定键，并让这些画面每帧多运行几次，所以获得的道具、经验和俘虏与正常点完完全相同。

可在 `[DungeonSkip]` 中设置：

| 设置 | 默认 | 说明 |
|---|---|---|
| `Enabled` | false | 是否开启（按 F3 切换） |
| `ToggleKey` | F3 | 开关按键 |
| `ExtraUpdates` | 10 | 这些画面每帧额外运行的次数，0–60 |
| `Types` | 41,79 | 要快进的画面类型：41 通关、79 经验结算（职业通关窗口请用 F4） |
| `AutoImprison` | true | 俘虏全部直接收监 |
| `SkipTalk` | true | 跳过迷宫内的对话 |
| `ShowIndicator` | true | 是否显示右上角的标签 |

### 跳过职业通关动画

按 **F4** 开启或关闭（会记住上次的设置）。开启时右上角会显示 `⏭ 跳过满级动画`。

职业升到满级时（强化满级、转职满级或游戏自己的强化都一样）会弹出职业通关窗口：窗口滑入、加成数字逐渐增加，还要点两次才能关闭。开启后这个窗口会自动快速走完并关闭，一个角色要连续通关十几个职业时只需反复点 **转职满级**。

和跳过迷宫结算一样，这里没有跳过任何游戏逻辑：职业通关加成仍由游戏自己的窗口在关闭时发放，结果与手动点完完全相同。迷宫经验结算中弹出的职业通关窗口也会一起快进。

可在 `[JobMasterSkip]` 中设置：

| 设置 | 默认 | 说明 |
|---|---|---|
| `Enabled` | false | 是否开启（按 F4 切换） |
| `ToggleKey` | F4 | 开关按键 |
| `ExtraUpdates` | 10 | 窗口每帧额外运行的次数，0–60（动画约 20 帧） |
| `AutoConfirm` | true | 自动按确定关闭窗口；关闭此项则只加快动画，仍需自己点击关闭 |
| `Types` | 80 | 要快进的画面类型：80 职业通关窗口。39 是"所有职业都已通关"的提示，但其他提示窗口也用这个类型，所以默认不包含 |
| `ShowIndicator` | true | 是否显示右上角的标签 |

### 道具快捷键

探索队伍（迷宫或海上探索）战斗中，在没有打开任何窗口时按一个键就使用一个药品，不用打开道具菜单再确认。默认只在战斗中生效，不在战斗时按键不会消耗道具（右上角提示"不在战斗中"）；船上的甲板战不算。效果和消耗与游戏自己的"使用"完全一样（直接调用游戏的使用窗口并自动确认）。

只有不需要指定船员的药品才能这样用：迷你回复药、回复药剂、回复秘药、SP回复水、SP回复药、SP能量饮料、光环之药、速度之药（才能提升药和知识之书要选船员，不支持）。

可在 `[ItemHotkey]` 中设置（键名用 Unity `KeyCode`，如 `Alpha3`、`Keypad1`、`F5`；`None` = 不设键）：

| 设置 | 默认 | 道具 |
|---|---|---|
| `HpSmall` | Alpha3 | 迷你回复药 |
| `HpMedium` | Alpha4 | 回复药剂 |
| `HpLarge` | Alpha5 | 回复秘药 |
| `SpSmall` / `SpMedium` / `SpLarge` | None | SP回复水 / SP回复药 / SP能量饮料 |
| `Aura` / `Speed` | None | 光环之药 / 速度之药 |
| `Enabled` | true | 是否启用 |
| `BattleOnly` | true | 只在探索队伍战斗中使用；false = 探索中任何时候都可使用 |
| `ShowToast` | true | 使用后在右上角显示道具名和剩余数量 |

### 资金流水

按 **F7** 显示或隐藏资金流水面板，查看本次启动以来每一笔钱的来源和去向：

- 按来源统计收入、支出、净额、占总支出的比例和次数，以及每小时的净收支。带 `·` 的来源（如 `设施使用·澡堂`、`港口商店·蛋`）归在同一组下，点组名可展开或收起。
- **设施使用**：船员每次使用船上设施时，游戏会从你的钱里扣除该设施的使用费（钱不够时不扣）。面板按设施细分，最近记录里会显示是谁使用的。金额与使用费不符的记为"其他"。
- 下方列出最近 300 笔变动。**重置**清空统计，从现在重新开始。
- 只保存在内存中，不写入任何文件，关闭游戏后清空。内存占用固定，不会随游戏时间增长。
- 来源名称是根据游戏代码推测的。如果钱的变化没有经过游戏的加钱函数，会记为"未归类"。

可在 `[MoneyLog]` 中设置：

| 设置 | 默认 | 说明 |
|---|---|---|
| `Enabled` | true | 是否记录 |
| `PanelKey` | F7 | 显示或隐藏面板的按键 |

### 船舱布局设计器

**[在线打开设计器](https://ruoanji.github.io/HSSQoL/designer/designer.html)**

设计器是一个独立的网页工具，用来规划两层船舱的设施摆放。可以直接打开上面的在线版，也可以下载仓库里的 `designer/designer.html` 用浏览器离线打开。导出文件只在你的浏览器里读取，不会上传。

1. 在游戏里按 **F9**，Mod 会把当前船只等级、两层船舱的布局、每种设施的等级、职业寝室和船员信息导出到 `BepInEx\hssqol-ship.json`。
2. 打开设计器，把这个文件拖进去（或点「载入导出文件」）。之后浏览器会记住它。

设计器里可以：

- 从左侧列表把设施**拖到**格子上（或单击选中再点格子）；拖动已放置的设施可移动，右键删除。列表可以按知识类型、额外效果类型、分类、是否解锁/拥有筛选，并按知识、额外效果、区域效果、参数、拥有数量等排序，并显示你拥有的数量（船上 + 仓库）和设计中已放置的数量（超出只提示，不限制）。
- 单击设施打开详情面板：逐项列出知识的计算过程（基础、等级、每个邻居给的额外加成、锻炼/10），参数值的每个邻居贡献，可直接调整该设施等级，还可选择一名船员计算他实际每次获得多少（賢さ、技能、喜欢的设施 ×1.5、每周/订阅加成）。悬停显示影响范围（距离 ≤ 3）。
- 点寝室可以选择住在这里的船员职业，寝室类型和对邻居的加成随之改变；载入导出文件时会自动标出游戏里住在每间寝室的船员。
- 切换船只等级 0–4（扩建后的格子大小、柱子和楼梯位置都按游戏规则计算），布局会像游戏一样跟着平移。
- 随意修改每种设施的等级，或一键全部设为 0 / 300 / 恢复游戏等级。
- 被围住（四周没有空地）的设施会标红；右侧汇总各知识类型的产出占比，并与「转职到所有职业所需知识」的比例对照。
- 保存 / 载入设计文件。

顶部的「模型校验」会用导出文件里游戏自己算出的数值检查设计器的计算，应显示全部一致。

| 设置（`[Export]`） | 默认 | 说明 |
|---|---|---|
| `ShipExportKey` | F9 | 导出按键 |
| `ExportOnLoad` | false | 读取存档后自动导出一次 |

## 三、危险区：可能被视为作弊

这些功能改变游戏时间或船员的行为规则，或者让游戏无人值守地自己玩。想保持原版体验就不要打开。

### 游戏加速

按 **F2** 开启或关闭加速。开启时右上角会显示 `▶▶ x5`。

可在 `[Speed]` 中设置：

| 设置 | 默认 | 说明 |
|---|---|---|
| `Multiplier` | 5 | 加速倍率，1–10，可以是小数 |
| `ToggleKey` | F2 | 开关按键 |
| `ShowIndicator` | true | 是否显示右上角的倍率标签 |

原理和 Cheat Engine 的变速功能相同：让游戏读到的时间（包括系统日期时间）走得更快。不受游戏内部帧率补偿机制的限制，倍率设多少就是多少。需要注意：

- 开关后需要几秒钟才会完全生效或恢复。
- 开启期间游戏内的日期时间会走得比现实快，关闭后也不会倒退回去（与 Cheat Engine 相同），直到重新启动游戏。这期间保存的存档会带有略微超前的时间。

### 连续探索

在港口点迷宫入口、选好队伍后，"出发"页面左下角的空位会出现 **连续探索（约 N 次）** 按钮（N = 体力 ÷ 该迷宫消耗）。点一下后会出发，并在每次通关回港后自动再次出发同一个迷宫，直到体力不够为止。

![出发页面左下角的「连续探索 约 2 次」按钮](docs/continuous-explore-button.webp)

- 连续探索期间总是跳过结算（无论 F3 是否开启），俘虏和迷宫内对话按 `[DungeonSkip]` 的 `AutoImprison`、`SkipTalk` 处理；出发时队员走向迷宫的动画也会跳过。不使用连续探索时，是否跳过仍由 F3 决定。
- 每次出发都走游戏自己的出发流程：体力扣除、队伍选择和检查与手动出发完全相同。
- 停止方法：探索中点港口的迷宫入口，在"正在探险"窗口左下角点 **停止连续探索**；或点右上角的"⟳ 连续探索 第N次"标签。当前这一次会照常打完（仍然跳过结算），之后不再出发。

  ![「正在探险」窗口左下角的「停止连续探索」按钮](docs/continuous-explore-stop.png)

- 以下情况也会自动停止：体力不足、没有通关（比如全灭）、只能通关一次的迷宫已通关、达到 `MaxRuns`。
- 需要消耗勋章的迷宫不显示按钮。

可在 `[ContinuousExplore]` 中设置：

| 设置 | 默认 | 说明 |
|---|---|---|
| `Enabled` | true | 是否显示按钮 |
| `ButtonX2` / `ButtonY2` | 0.067 / 0.921 | 按钮中心位置（窗口宽、高的比例） |
| `IdleFrames` | 30 | 回港后等待多少帧没有窗口才再次出发 |
| `MaxRuns` | 0 | 最多连续几次，0 = 直到体力用完 |

### 满仓自动转职

按 **F5** 开启或关闭（会记住上次的设置）。强化道具达到持有上限后，之后掉落的同种道具会被直接丢掉。开启后，一种强化道具达到上限时，Mod 会自动对一名战斗队伍成员执行转职满级，并先吃掉满仓的道具：

- 等到安全时才执行：没有打开任何窗口或菜单、探索队伍不在战斗中、连续转职没在进行。
- 队员按队伍、按位置轮流。只选当前职业已满级、有可转的职业、并且道具够把新职业升到满级的队员，不会把队员留在低等级的新职业上。
- 选职业的规则和转职满级相同（包括 `[JobSwitch] AllowMedalJobs`）；`[PartyChain] Mode = Balance` 时按均衡模式挑选，见上文「队伍连续转职」。
- 喂食时先吃满仓的道具，直到比上限少 `Headroom` 个，给下次掉落留出空间。
- 每次转职（以及道具满仓但没有合适队员时）都会列在 F8 面板里。

和转职满级一样，**转职会扣掉所需的知识等级**，这里是在你没有操作时自动扣的。

| 设置（`[CapSwitch]`） | 默认 | 说明 |
|---|---|---|
| `Enabled` | false | 是否开启（按 F5 切换） |
| `ToggleKey` | F5 | 开关按键 |
| `Headroom` | 5 | 先把满仓的道具吃到比上限少几个 |
| `ShowIndicator` | true | 开启时在右上角显示标签 |

### 船员只做勾选的活动

游戏里给船员勾选的活动（收集甲板道具、补给、解析、使用船内设施）原本只是“优先做”：勾了的先试，没勾的照样会做。打开 `[CrewWork] StrictCheckboxes` 后，船员**只做勾选的活动**：

- **勾了一个或多个**：只在勾选的活动里挑，挑法和游戏原本一样（见下）。没勾的活动完全不做。
- **一个都没勾**：和原版游戏一样，什么都可能做。
- 全部勾选也和原版一样（所有活动都允许）。
- 不勾“船内设施”就不会去用设施，既省下设施使用费，也不会从设施获得知识。
- **解析就是去解析室**：游戏里“船内设施”也可能挑中解析室（仓库里有待解析的道具时），船员在那里同样会解析。所以没勾“解析”的船员也不会被派去解析室，解析只由勾了“解析”的船员来做。
- 判断勾选用的是游戏自己的方法，所以游戏里对全体船员统一设置的活动同样有效。只影响船员，不影响商人和访客。
- 打开方法：在 `BepInEx\config\hssqol.cfg` 的 `[CrewWork]` 下把 `StrictCheckboxes` 改为 `true`，然后重启游戏。没有快捷键。

游戏原本的挑法：按 收集 → 补给 → 解析 → 船内设施 的顺序，勾了的排在前面。勾 1 个时它每次都强制尝试；勾 2 个时各有 50%，勾 3 个时各有 25%；没被强制时要满足它自己的条件（随机或数量判断）才会做。船内设施不受强制影响。全部勾选和都不勾时没有强制，顺序不变。

| 设置 | 默认 | 说明 |
|---|---|---|
| `StrictCheckboxes` | false | 船员只做勾选的活动 |

### 战斗队伍成员不去收获设施

打开 `[PartyNoHarvest] Enabled` 后，**编入战斗队伍的船员**不会自己去收获设施：农田、植树厂、牧场（鸡、猪、牛）。这五种是游戏里仅有的会产出收获物的设施。不在队伍里的船员照常去收获。

- 队伍成员仍会去其他设施，也照常做其他活动。
- 收获只能靠不在队伍里的船员，所以队伍外的船员很少时，收获会变慢。
- 和“船员只做勾选的活动”可以同时打开：队伍成员仍按勾选挑活动，只是挑设施时跳过收获设施。
- 打开方法：在 `BepInEx\config\hssqol.cfg` 的 `[PartyNoHarvest]` 下把 `Enabled` 改为 `true`，然后重启游戏。没有快捷键。
- 每次有人选中收获设施（每次启动前 100 次）会写入日志，但只在打开 `[Debug] VerboseLog` 时记录。如果有队伍成员选中了收获设施，会以警告显示。

| 设置 | 默认 | 说明 |
|---|---|---|
| `Enabled` | false | 战斗队伍成员不去收获设施 |

## 其他

- **鼠标滚轮**：在列表中用滚轮代替上下方向键（`[Input]`：`WheelScroll`、`WheelInvert`、`WheelStepsPerNotch`）。右键保持游戏原本的功能。
- **F1**：显示或隐藏调试面板（强化满级的最近一次结果），每次启动默认关闭（`[Debug]`）。
- **`[Debug] VerboseLog`**（默认关闭）：把 Mod 的诊断信息（喂食步骤、转职、连续探索、补丁列表等）写进 `BepInEx\LogOutput.log`。警告和错误总会记录。排查问题时打开，改完需重启游戏。

## 参考资料

[`docs/`](docs/) 里是从游戏自身数据表导出的资料，用来理解和验证 Mod 的计算。下面的链接直接打开在线网页（可排序、可筛选）；同名的 `.md` 版本也在 `docs/` 里。

| 资料 | 内容 |
|---|---|
| [职业](https://ruoanji.github.io/HSSQoL/docs/jobs.html) | 全部 49 个职业：各等级属性、转职所需知识、通关奖励、对应寝室 |
| [设施](https://ruoanji.github.io/HSSQoL/docs/facilities.html) | 全部 80 种设施：知识、额外效果、区域效果和参数的计算规则 |
| [解析](https://ruoanji.github.io/HSSQoL/docs/analyze.html) | 每种解析道具在各等级能变成什么，以及实际概率 |
| [掉落](https://ruoanji.github.io/HSSQoL/docs/loot.html) | 每片海域和每个迷宫的敌人掉落与宝箱 |
| [港口](https://ruoanji.github.io/HSSQoL/docs/ports.html) | 各港口的空地、固定建筑和迷宫入口，以及迷宫体力消耗 |
| [装备与道具](https://ruoanji.github.io/HSSQoL/docs/gear.html) | 全部 138 件装备：各难度的锻造满级、满级属性、锻造 EXP、价格和素材 EXP 规则；全部 125 种道具：强化道具的 EXP 范围、属性提升、上限和买卖价（另有 `equipment.md`、`items.md`） |
| [海上遇敌与海域 Boss](docs/encounters.md) | 海上、港口停泊和海域调查时上船的怪物来自哪张敌人表，以及海域 Boss 何时出现 |
| [迷宫战斗](docs/dungeon-fights.md) | 迷宫里一场随机战斗由几组敌人组成、敌人从哪张表来、各游戏模式下的敌人等级，以及 BOSS 何时只出现一次 |
| [自由对战对手](https://ruoanji.github.io/HSSQoL/docs/freebattle.html) | 游戏自带的 142 支自由对战舰队：按 Net 海贼等级分档、每支舰队的船员和怪物阵容，以及对手的抽选规则和对手船出现的位置 |
| [布局设计器数据](docs/layout-data.md) | 船舱布局设计器用到的数据和规则；原始数据在 [`docs/data/`](docs/data/) |
| [长时间游玩变慢的调查记录](docs/perf-investigation.md) | 游戏越玩越卡的排查记录（暂停中）：测到的数据、已排除的原因、未解决的问题和继续调查的方法 |

重新生成：在游戏里按 **F10**（`DataDump`）导出 `BepInEx\hssqol-data.json`，然后在 `docs` 文件夹运行 `python make_loot.py`、`python make_ports.py`、`python make_jobs_html.py` 或 `python make_facilities_html.py`。脚本按 `HSS_GAME_DIR` 环境变量找游戏目录，也可以把 JSON 路径作为第一个参数传入。

## 编译

需要 .NET SDK 6 或更新版本，以及一个已安装 BepInEx 并至少运行过一次的游戏目录（编译时要引用 `BepInEx\core` 和 `BepInEx\interop` 里的 DLL）。

```
dotnet build -c Release -p:GameDir="D:\SteamLibrary\steamapps\common\High Sea Saga DX"
```

仓库可以放在任何位置。游戏目录按以下顺序确定：

1. 命令行参数 `-p:GameDir="..."`
2. 环境变量 `HSS_GAME_DIR`（设置一次即可，之后直接 `dotnet build -c Release`）
3. Steam 默认位置 `C:\Program Files (x86)\Steam\steamapps\common\High Sea Saga DX`

编译完成后会自动把 `HSSQoL.dll` 复制到 `BepInEx\plugins\`。游戏运行时 DLL 被占用，会跳过复制并给出警告。

## 许可证

[MIT](LICENSE)

---

<a id="english"></a>

# HSSQoL — Quality-of-life mod for High Sea Saga DX

[中文](#chinese) | **English**

HSSQoL is a quality-of-life mod for Kairosoft's *High Sea Saga DX* (大海贼探险物语DX; Steam / Windows). It runs on BepInEx 6 and doesn't modify any game files. Its features fall into three groups:

### 1. Fixes for the original game

Fixes for bugs in the game itself and for things missing from the PC version. They don't change the game's rules.

- **[Re-equip job skill after switching](#re-equip-job-skill-after-switching-转职后装回技能)**: an equipped job skill (e.g. 忍者's) is no longer lost after changing jobs. Works for the game's own job change and for 转职满级.
- **[Fix 节约心 (Thrift skill)](#fix-节约心-thrift-skill)**: 怪盗's skill 节约心 does nothing in the original game; with the fix it waives facility fees at its stated chance.
- **[Dungeon formation fit](#dungeon-formation-fit)**: with 4 crew per row, the bottom crew member of each row is no longer cut off in dungeon battles.
- **[Return to title](#return-to-title-回到标题)**: puts back the 回到标题 button the PC version's main menu lacks, beside the 系统 tab.

### 2. Quality of life

Saves repetitive clicking; the results are the same as doing it by hand.

- **[Power up to max (强化满级)](#power-up-to-max)**: picks the food automatically and levels a character's current job to max in one click.
- **[Switch job and max (转职满级)](#switch-job-and-max-转职满级)**: on the job-change page, one click switches to the next unmastered job and levels it to max.
- **[Chain job switches (连续转职)](#chain-job-switches-连续转职)**: on the job-change page, repeats 转职满级 until no job can be switched to or every job is mastered.
- **[Chain job switches for the whole party (队伍连续转职)](#whole-party-队伍连续转职)**: one button in the F8 panel runs 连续转职 on every combat-party crew in turn, stops when power-up items or medals run short, and lists in the panel how many jobs each crew mastered.
- **[Bulk sell (批量出售)](#bulk-sell-批量出售)**: in port shops, one click sells surplus equipment, food and potions.
- **[Sell all eggs (全部出售)](#sell-all-eggs-全部出售)**: at the monster ranch, one click sells every egg in your warehouses.
- **[Add all compatible (投入所有相性相符)](#add-all-compatible-投入所有相性相符)**: at the smith, one click reforges the item to max level with every compatible piece (same type and weight, 150% EXP).
- **[Skip dungeon clear (跳过迷宫结算)](#skip-dungeon-clear-跳过迷宫结算)**: toggled with F3. The clear banner, chest showcase, party EXP screen, prisoner list and in-dungeon dialogue go by in a moment.
- **[Skip job-mastered animation (跳过职业通关动画)](#skip-job-mastered-animation-跳过职业通关动画)**: toggled with F4. The window shown when a job reaches max level goes by in a moment, so chaining 转职满级 needs no clicking through.
- **[Item hotkeys (道具快捷键)](#item-hotkeys-道具快捷键)**: during an exploring party's fight, press 3 / 4 / 5 to use an HP drug; SP, aura and speed drugs can get keys too.
- **[Money flow (资金流水)](#money-flow-资金流水)**: press F7 to see where your money comes from and goes, totalled by source (shops, battles, each facility's usage fee and so on).
- **[Ship layout designer](#ship-layout-designer)**: press F9 to export your ship's data and layout for the [web-based planner](https://ruoanji.github.io/HSSQoL/designer/designer.html) to load.
- **[Mouse wheel](#other)**: scrolls up and down in lists.

### 3. Danger zone: may count as cheating

These change the game's clock or the rules crew follow, or let the game play itself unattended, which noticeably changes the game's pace and difficulty. Leave them off for the original experience. Apart from the continuous-explore button, they're all off by default.

- **[Speed-up](#speed-up)**: toggled with F2, at a multiplier you choose. The game's clocks, including the system date, run faster.
- **[Continuous explore (连续探索)](#continuous-explore-连续探索)**: one click on the dungeon depart page re-runs the same dungeon until stamina runs out, with no input needed.
- **[Auto job switch on full items (满仓自动转职)](#auto-job-switch-on-full-items-满仓自动转职)**: toggled with F5. When a power-up item reaches its inventory cap, a combat-party crew gets 转职满级 automatically (crews take turns; in Balance mode medal jobs go to the crews with the fewest masteries), spending knowledge (and in Balance mode medals) without you pressing anything.
- **[Crew only do checked activities (船员只做勾选的活动)](#crew-only-do-checked-activities-船员只做勾选的活动)**: crew do only the activities checked in their activity settings; in the original game the boxes are only a priority (turn it on in the config file).
- **[Party crew skip harvest facilities (战斗队伍成员不去收获设施)](#party-crew-skip-harvest-facilities-战斗队伍成员不去收获设施)**: crew in a combat party stay away from farms, tree farms and ranches (turn it on in the config file).

## Install

### Step 1: Install BepInEx 6 (IL2CPP build)

The game is built with Unity's **IL2CPP** backend, not Mono. The stable BepInEx 5 only supports Mono, so you need the **IL2CPP build of BepInEx 6**. BepInEx 6 is still in pre-release, so it comes from the bleeding-edge build page.

1. Go to <https://builds.bepinex.dev/projects/bepinex_be> and download the file named like `BepInEx-Unity.IL2CPP-win-x86-6.0.0-be.<number>+<hash>.zip`.
   - It must be **`Unity.IL2CPP`** (not `Unity.Mono`).
   - It must be **`win-x86`**: the game is 32-bit, and the x64 build won't load.
   - Tested with **6.0.0-be.793**. Newer be builds usually work too.
2. Open the game folder: in Steam, right-click the game → Manage → Browse local files (the folder containing `KairoGames.exe`).
3. Extract everything from the zip into that folder. Afterwards you should see `BepInEx\`, `dotnet\`, `winhttp.dll` and `doorstop_config.ini` next to `KairoGames.exe`.
4. Start the game once. The first start is **slow** (a minute or two): BepInEx downloads Unity's base libraries, so it needs internet, and generates `BepInEx\interop`. Once the title screen appears, close the game.
5. Open `BepInEx\LogOutput.log`. If it contains `Chainloader startup complete`, BepInEx is working.

### Step 2: Install the mod

1. Get `HSSQoL.dll`: download it from [Releases](https://github.com/RuoanJi/HSSQoL/releases), or build it yourself (see Building below).
2. Put it in `BepInEx\plugins\` (create the folder if it doesn't exist).
3. Start the game and load your save. The config file `BepInEx\config\hssqol.cfg` is created on the first run. Restart the game after changing it.

**Uninstall:** delete `BepInEx\plugins\HSSQoL.dll`. To remove BepInEx entirely, also delete `winhttp.dll` from the game folder (without it, BepInEx no longer loads).

## 1. Fixes for the original game

Fixes for bugs in the game itself and for things missing from the PC version.

### Re-equip job skill after switching (转职后装回技能)

A job's own skill can't go in a skill slot while you're on that job (the job gives it anyway). So when you switch into a job whose skill you have equipped, the game takes it off, remembers it, and is meant to put it back on the next job change.

The catch: the game only puts it back if **the next job's skill isn't learned yet**. Mastering a job counts as learning its skill, so when re-mastering jobs almost every job's skill is learned and the skill never comes back. For example: equip 忍者's skill, switch to 忍者, master it, switch to another job, and 忍者's skill is gone.

The mod puts the remembered skill back **after every job change**:

- **Both kinds of job change**: the game's own (picking a job on the job-change page and confirming) and the 转职满级 button.
- **Any job**: it restores whichever skill the game remembered for that character, so it isn't specific to 忍者.
- **Game rules apply**: nothing is equipped if the skill is already equipped, is the new job's own skill, or doesn't fit in the skill slots (that last case is logged).
- **One skill**: like the game, each character remembers only the most recently removed skill. If you take that skill off yourself, the next job change equips it again.
- **Nothing extra saved**: it uses data the game already keeps in its save; the mod stores nothing in the save or the config.

Setting: `RestoreSkill` under `[JobSwitch]` (default true). Turn it off for the game's original behaviour.

### Fix 节约心 (Thrift skill)

**This is a bug in the game itself, and this feature fixes it.** 怪盗's job skill 节约心 (JP 節約の心) says "high chance to save on ship facility fees", but in the original game it **does nothing**: when a crew uses a facility, the game checks for the skill and rolls the chance, then throws the result away and charges the full fee anyway.

With `[ThriftFix] Enabled` on (the default), a crew with 节约心 set uses a ship facility for free with the skill's own chance (60%): no gold or research points are taken.

- Only the crew using the facility counts; other crew are unaffected.
- The price shown in the facility menu doesn't change; only the actual payment may be free.
- For the original (bugged) behaviour, set `Enabled` to `false` under `[ThriftFix]` in `BepInEx\config\hssqol.cfg`, then restart the game.

| Setting | Default | Meaning |
|---|---|---|
| `Enabled` | true | Fix the 节约心 skill doing nothing |

### Dungeon formation fit

Once your fleet has 4 battle lines (4 slots per row in the formation editor), dungeon battles draw the bottom slot of each row below the battle strip at the bottom of the screen, for crew and enemies alike. It looks as if someone is missing. They are still fighting; you just can't see them.

In dungeon battles the mod packs each row's 4 slots closer together so the bottom slot lands inside the strip:

- **The battle strip itself is unchanged**: same size and place. Only where each fighter stands inside it moves.
- **Tightened from the bottom up**: the bottom slot moves up the most, each slot above it less, and the top one barely moves. That's why the top row overlaps the health bar slightly; it already did in the game's own layout.
- Left-right positions are unchanged, and the enemy side gets the same treatment.
- Only dungeon battles with 4 per row are affected. Every other battle keeps the game's layout.
- **Display only**: which row anyone is in, and whether they can attack, is exactly as before.

| Slot (on screen) | Game | Mod | Moved up by |
|---|---|---|---|
| Bottom | 83 | 67 | 16 |
| 2nd from bottom | 65 | 54 | 11 |
| 3rd from bottom | 47 | 41 | 6 |
| Top | 29 | 28 | 1 |

Values are the game's battle coordinates; smaller is higher on screen. The top slot sits at `BottomY − 3 × SlotSpacing`.

Settings, under `[FormationFit]` (take effect after restarting the game):

| Setting | Default | Meaning |
|---|---|---|
| `Enabled` | true | Tighten the formation |
| `BottomY` | 67 | Height of each row's bottom slot; smaller is higher (the game uses 83 with 4 per row, 67 with 3 per row) |
| `SlotSpacing` | 13 | Gap between neighbouring slots in a row (the game uses 18 with 4 per row). 12 moves the top row a bit further from the health bar |

### Return to title (回到标题)

The PC version's main menu has no "return to title" entry under 系统 (System), although the game still has the flow behind it. The mod adds a **回到标题** button beside the 系统 tab: one click goes back to the title screen, so you can load another save without quitting the game.

- **Going to the title doesn't save.** Save first.
- The button only shows while the main menu's 系统 tab is open.

| Setting (`[GoTitle]`) | Default | What it does |
|---|---|---|
| `Enabled` | true | Show the 回到标题 button |
| `SystemTab` | 0 | The 系统 tab's internal number; normally leave it alone |

## 2. Quality of life

Saves repetitive clicking. Each feature goes through the game's own code, so the results are the same as doing it by hand.

### Power up to max

![Power-up-to-max button](docs/feed-button.png)

In the character menu, a round **强化满级** ("power up to max") button appears to the right of 强化 (Power up). The team power-up icon moves over one slot. One click feeds the character until their current job reaches max level. It then grants the job-clear bonus (the star next to 转职 goes up by one), just like the game's own power-up flow.

The button appears in three places:

- the crew list → click a character
- Main menu → combat roster → click a character in a party
- the job-change page, between 确定 (Confirm) and 道具 (Items) at the bottom (next to 转职满级, see below)

On reaching max level, the game's own Job Master window opens, with the job-clear animation. When you close it, the game grants the job-clear bonus exactly as its own flow does. Set `JobClearWindow` to false to grant it silently instead.

#### How it picks food

The game's own bulk feed eats the whole amount you select, even long after the character hits max level, and the extra EXP is wasted. Power up to max feeds one bite at a time and re-plans before every bite:

1. **EXP still needed:** EXP to max the current job, minus current EXP.
2. **EXP per food:** each food gives a random amount per bite (新鲜蔬菜, for example, gives about 78–88). The mod samples each food to get its average.
3. **Stat bonuses first:** only foods that fit within the remaining EXP need are considered. If any of them can still raise a stat (below that food's cap), it picks the one with the **best expected stat gain per EXP**. Each food raises one stat by 0–1 or 0–2 per bite, and a job only takes so much EXP, so small foods mean more bites and more stat gains. That also leaves big, rare dishes alone. Once a stat reaches a food's cap, it moves on to a food for another stat. Turn this step off with `PrioritizeStats`.
4. **Then EXP efficiency, most plentiful food first:** among foods whose average EXP fits within the remaining need, it eats the one you **hold the most of** (ties go to the smaller EXP). That spares rare high-tier dishes and evens out your stocks over time. It deliberately does not pick the biggest food first.
5. **Minimal overshoot:** when every food would overshoot, it eats the **smallest** one, so at most one small bite of EXP is wasted.

In testing, two characters went from Lv 12–13 to Lv 35 in about 100 bites each, overshooting by only a few dozen EXP.

#### Exactly what the game's own power-up does

Every bite follows the game's own power-up rules. These were read from the game's code and checked against the game's own power-up window, result for result:

- **Stat bonuses:** each food raises each stat by a random amount within a range, up to a cap set by the food's tier: (tier + 1) × 10, i.e. 10 / 20 / 30 / 40. The cap is checked against the character's total bonus for that stat (including job-clear bonuses). Once a stat reaches a food's cap, that food no longer raises it.
- **EXP:** added in slices, like the game, so reaching max level is handled exactly as the game does.
- **Job clear:** grants the job-clear bonus. Once every job has been mastered, the mastered-job list resets, per the game's rules.

If there isn't enough food to reach max, it uses all allowed food, stops short of max, and does not grant the job-clear bonus.

With `[Debug] VerboseLog` on, every bite is logged to `BepInEx\LogOutput.log` (lines starting with `[autofeed]`): the food, EXP and level before and after, and the stock left.

Settings, under `[AutoFeed]` in `BepInEx\config\hssqol.cfg`:

| Setting | Default | Meaning |
|---|---|---|
| `KeepAtLeast` | 0 | Never take any food below this count |
| `ExcludeIds` | empty | Comma-separated food ids never to use, e.g. `22,23`. Each feed logs every food's id at the start |
| `MaxBites` | 3000 | Safety cap on bites per feed |
| `PrioritizeStats` | true | Prefer foods that can still raise a stat (step 3) |
| `StatFoodMaxTier` | 3 | Highest food tier that may be spent on stats (0–3). Lower it to keep rare dishes |
| `JobClearWindow` | true | On reaching max, open the game's own Job Master window. If false, grant the bonus silently |
| `ButtonConfirm` | false | If true, the button needs two clicks: preview, then feed |
| `Method` | Direct | `Direct`: instant, no animation. `Game`: uses the game's own team power-up window instead, with one level-up animation per food |

### Switch job and max (转职满级)

On the job-change page, a **转职满级** ("switch job and max") button sits to the right of 强化满级. When the current job is at max level, one click:

1. goes through the job list from the top and picks the first job that **isn't mastered yet** and that you **can switch to now** (the game's own check: knowledge levels, number of mastered jobs, medals);
2. switches to it, step for step the same as confirming a job change in the game;
3. then runs 强化满级 on the new job.

Notes:

- Like the game's own job change, **switching spends the required knowledge levels**.
- Jobs that cost medals are skipped by default, so medals are never spent behind your back. Set `AllowMedalJobs` under `[JobSwitch]` to true to include them.
- Nothing happens if the current job isn't at max level. If it's at max but the job-clear bonus hasn't been granted yet, the Job Master window opens first; press again after closing it.
- The game's confirm dialog and "job changed" screen aren't shown.
- After the switch, the job skill the game took off earlier is equipped again; see "Re-equip job skill after switching" below.

| Setting (`[JobSwitch]`) | Default | What it does |
|---|---|---|
| `Enabled` | true | Show the 转职满级 button |
| `ChainButton` | true | Show the 连续转职 button (see below) |
| `AllowMedalJobs` | false | Also pick jobs that cost medals (the medals are spent) |
| `RestoreSkill` | true | After every job change, re-equip the job skill the game took off |

### Chain job switches (连续转职)

The **连续转职** ("chain job switches") button, right of 道具 (Items) on the job-change page, runs 转职满级 again and again. It stops when:

- no unmastered job can be switched to right now (usually not enough knowledge levels);
- the character has mastered every job (the round is over; the game clears the mastered list);
- there isn't enough food to bring the new job to max level;
- you leave the job-change page, or press 连续转职 again.

Between steps it waits for the game's windows (the Job Master window, and the power-up windows with Method = Game) to close. With "Skip job-mastered animation" (F4) on they close by themselves and the whole run needs no input; with it off, the chain carries on after you click each one away. When it ends, the game's own dialog shows why it stopped, how many jobs were mastered in this run, and which ones.

If the character still has knowledge left after mastering every job, press it again to start the next round.

#### Whole party (队伍连续转职)

The **队伍连续转职** button at the top right of the F8 panel runs 连续转职 on every combat-party crew, party by party and slot by slot, without opening any page or window (the job-clear bonus is granted directly). A crew whose current job isn't at max is powered up to max first.

- When a crew has no job it can switch to (not enough knowledge) or completes the round, it moves on to the next crew;
- when the power-up items can't bring the new job to max, the whole run stops (checked before switching, so no crew is left at a low level on a new job);
- with `AllowMedalJobs` on (or in Balance mode), when there aren't enough medals for a job, the whole run stops.

At the end the panel's 转职记录 list shows how many jobs each crew mastered and its lifetime total (crews that mastered none share one line) and, if the run stopped early, why (not enough power-up items or medals).

**Balance mode** (`[PartyChain] Mode = Balance`; the button reads **队伍均衡转职**): for when medals, not knowledge, are the bottleneck.

1. Every crew first masters all the jobs that cost no medals;
2. then medal jobs go to the crew with the fewest masteries in total (the game's own saved lifetime count, +1 per job mastered), one job at a time, plus any medal-free jobs that unlocks;
3. a crew more than `ToleranceRounds` (default 1) rounds ahead of the lowest one waits until the others catch up (one round = mastering every job once). Crews that can't switch yet (not enough knowledge) are passed over.

Balance mode spends medals whatever `AllowMedalJobs` says.

The same setting drives **[Auto job switch on full items](#auto-job-switch-on-full-items-满仓自动转职)** (满仓自动转职, F5, in the danger zone below): in Balance mode, when a power-up item is full, a crew with a medal-free job to switch to goes first (crews take turns); only when there's none does a medal job go to the crew with the fewest masteries in total (within the lowest + `ToleranceRounds` rounds).

Game windows must be closed first. Parties out exploring are included too.

### Bulk sell (批量出售)

On a port shop's sell screen (weapon, armour or item shop), a **批量出售** button appears on the right, above 返回 (Back). One click sells surplus stock straight away, with no confirmation:

1. Nothing happens while the holding cap is below 100 (items and equipment share one cap).
2. Anything you hold more than 50% of the cap of is sold down to 30.
3. Only these qualify: **all equipment** (weapons, shields, head, body, accessories), **power-up food**, and **HP / SP potions**. Nothing else is ever sold: materials, egg-colour items, knowledge books, star-up items, other potions, job items and so on.
4. Gear your crew are wearing isn't counted as stock, so it's never sold.

Prices and stock changes are exactly what the game's own selling does.

| Setting (`[AutoSell]`) | Default | What it does |
|---|---|---|
| `Enabled` | true | Show the bulk-sell button |
| `ThresholdPercent` | 50 | Sell once you hold more than this percentage of the cap |
| `Keep` | 30 | How many of each to keep |
| `MinCap` | 100 | Don't sell while the holding cap is below this |
| `ExcludeIds` | (empty) | Never sell these. Comma-separated: names as shown in game, or `e:<id>` (equipment) / `i:<id>` (items) |
| `ButtonX` / `ButtonY` | 260 / 199 | Button position |

### Sell all eggs (全部出售)

At a port's monster ranch, choose the first menu option. The 选择想要出售的蛋 (choose eggs to sell) list then gets a **全部出售** button on the bottom left, above 切换 (Switch). One click sells every egg in the list, with no confirmation, then a pop-up shows how many eggs were sold and for how much.

Each egg is sold exactly as the game sells one: its price is added to your money and it's removed from the warehouse it was in.

| Setting (`[EggSell]`) | Default | What it does |
|---|---|---|
| `Enabled` | true | Show the sell-all button |
| `Line1` / `Line2` | 全部 / 出售 | Button text |
| `ButtonX3` / `ButtonY3` | -36 / 157 | Button position |

### Add all compatible (投入所有相性相符)

At the smith, after you pick the item to reforge, the material page gets a **投入所有相性相符** button on the bottom right, above 返回 (Back). One click opens a confirmation showing how many pieces will be used, the total gold and the expected level. Choose yes and the reforging is done in one go, with no placing materials and pressing 合成 (Combine) over and over:

1. Only pieces **compatible** with the base are used (same type and weight, 150% EXP, shown with ○ in the list). In the game's data, head, body and accessories are one type, and shields share the fist type, so those match each other when the weight is the same.
2. At least 10 of each piece are kept (the item being reforged doesn't count).
3. The most EXP per gold goes first.
4. It stops at max level; the last reforge takes only as much as max level needs, so nothing is wasted. It also stops when you can't pay for the next reforge.
5. Behind the scenes it repeats the game's own reforge (up to the material-slot limit each time). Each one's price, money taken, materials used and EXP are exactly what a manual 合成 does. Afterwards you're back on the item list.

| Setting (`[SmithFeed]`) | Default | What it does |
|---|---|---|
| `Enabled` | true | Show the button |
| `Keep` | 10 | How many of each piece to keep |
| `StopAtMaxLevel` | true | In the last reforge, add only what max level needs |
| `Confirm` | true | Ask before reforging |
| `ButtonX` / `ButtonY` | 272 / 172 | Button position |

### Skip dungeon clear (跳过迷宫结算)

Press **F3** to turn it on or off (the setting is remembered). While it's on, `⏭ 跳过结算` shows in the top-right corner. Then:

- The dungeon clear banner, the chest-by-chest loot showcase, the party EXP screen and its "click to continue" waits all run through quickly by themselves.
- Every prisoner goes straight to prison (the same as the game's "imprison all" and "yes"), with no list or prompt. If the prison is full, the rest go on deck, as the game normally does.
- Dialogue inside dungeons (such as before a boss fight) is skipped. Dialogue outside dungeons isn't affected.

Pop-ups such as a monster evolution still need a click. The job-mastered window is handled by F4 (next section).

No game logic is skipped: the mod presses OK for you and runs those screens several extra times per frame, so the items, EXP and prisoners you get are exactly the same as clicking through.

Settings, under `[DungeonSkip]`:

| Setting | Default | Meaning |
|---|---|---|
| `Enabled` | false | On or off (F3 toggles it) |
| `ToggleKey` | F3 | Key that toggles it |
| `ExtraUpdates` | 10 | Extra runs per frame for those screens, 0–60 |
| `Types` | 41,79 | Screen types to fast-forward: 41 clear, 79 party EXP (for the job-mastered window, use F4) |
| `AutoImprison` | true | Send all prisoners straight to prison |
| `SkipTalk` | true | Skip dialogue inside dungeons |
| `ShowIndicator` | true | Show the label in the top-right corner |

### Skip job-mastered animation (跳过职业通关动画)

Press **F4** to turn it on or off (the setting is remembered). While it's on, `⏭ 跳过满级动画` shows in the top-right corner.

When a job reaches max level (through 强化满级, 转职满级 or the game's own power-up), the game opens its job-mastered window: it slides in, counts the bonus numbers up and needs two clicks to close. With this on, the window runs through and closes by itself, so mastering a dozen jobs on one character is just pressing **转职满级** repeatedly.

As with skipping the dungeon clear, no game logic is skipped: the job-clear bonus is still granted by the game's own window when it closes, exactly as if you'd clicked through. Job-mastered windows that pop up during the dungeon party EXP screen are fast-forwarded too.

Settings, under `[JobMasterSkip]`:

| Setting | Default | Meaning |
|---|---|---|
| `Enabled` | false | On or off (F4 toggles it) |
| `ToggleKey` | F4 | Key that toggles it |
| `ExtraUpdates` | 10 | Extra runs per frame for the window, 0–60 (the animation is about 20 frames) |
| `AutoConfirm` | true | Press OK for you so the window closes by itself; off: only the animation is sped up and you click to close |
| `Types` | 80 | Screen types to fast-forward: 80 job-mastered window. 39 is the "all jobs mastered" message, but other message windows share that type, so it's left out by default |
| `ShowIndicator` | true | Show the label in the top-right corner |

### Item hotkeys (道具快捷键)

While an exploring party (dungeon or sea exploring) is in a fight and no window is open, one key press uses one drug, without opening the item menu and confirming. By default it only works during a fight: outside one the key uses nothing (a "不在战斗中" note shows at the top right). Deck battles on the ship don't count. It uses the game's own "use" window and confirms it automatically, so the effect and cost are exactly the game's.

Only the drugs that need no target crew work this way: 迷你回复药, 回复药剂, 回复秘药, SP回复水, SP回复药, SP能量饮料, 光环之药 and 速度之药 (才能提升药 and the knowledge books need a crew pick, so they're not supported).

Settings in `[ItemHotkey]` (Unity `KeyCode` names such as `Alpha3`, `Keypad1`, `F5`; `None` = no key):

| Setting | Default | Item |
|---|---|---|
| `HpSmall` | Alpha3 | 迷你回复药 |
| `HpMedium` | Alpha4 | 回复药剂 |
| `HpLarge` | Alpha5 | 回复秘药 |
| `SpSmall` / `SpMedium` / `SpLarge` | None | SP回复水 / SP回复药 / SP能量饮料 |
| `Aura` / `Speed` | None | 光环之药 / 速度之药 |
| `Enabled` | true | Turns the hotkeys on or off |
| `BattleOnly` | true | Only use items during an exploring party's fight; false = any time while exploring |
| `ShowToast` | true | Shows the item name and how many are left at the top right after each use |

### Money flow (资金流水)

Press **F7** to show or hide the money flow panel. It shows where every coin came from and went since the game started:

- Income, spending, net, share of total spending and count per source, plus the net per hour. Sources with a `·` (such as `设施使用·澡堂` or `港口商店·蛋`) fold under one group; click the group name to expand or collapse it.
- **Facility use (设施使用)**: each time a crew member uses a facility on your ship, the game takes that facility's usage fee from your money (only if you can afford it). The panel splits this per facility, and the recent list shows who used it. Amounts that don't match the fee are marked 其他.
- Below, the latest 300 changes. **重置** clears the totals and starts again from now.
- Kept in memory only: nothing is written to disk, and it's cleared when the game closes. Memory use is fixed and doesn't grow with play time.
- Source names are inferred from the game's code. Money that changes without going through the game's add-money function shows as 未归类.

Settings, under `[MoneyLog]`:

| Setting | Default | Meaning |
|---|---|---|
| `Enabled` | true | Record money changes |
| `PanelKey` | F7 | Key that shows or hides the panel |

### Ship layout designer

**[Open the designer online](https://ruoanji.github.io/HSSQoL/designer/designer.html)**

The designer is a standalone web page for planning the facilities on both ship floors. Use the online version above, or download `designer/designer.html` from the repo and open it offline in any browser. Your export file is only read in your browser and never uploaded.

1. In game, press **F9**. The mod writes your ship level, both floors, each facility type's level, job bedrooms and crew to `BepInEx\hssqol-ship.json`.
2. Open the designer and drop that file on it (or use “Load export…”). The browser remembers it afterwards.

In the designer you can:

- **Drag** facilities from the palette onto the floor (or click one, then a tile); drag placed pieces to move them, right-click to remove. The palette filters by knowledge type, extra-effect type, category and unlocked/owned, sorts by knowledge, extra effect, area effect, param value, owned count and more, and shows how many you own (on the ship + in storage) next to how many the design uses (going over only warns, it doesn't block).
- Click a piece to open its panel: a step-by-step knowledge calculation (base, level, each neighbour's extra bonus, training ÷ 10), each neighbour's share of the param value, a level control for that facility type, and a crew picker that shows what a given crew member actually gets per visit (wisdom, skill, favourite ×1.5, weekly/subscription). Hovering shows its range (distance ≤ 3).
- Click a bedroom to pick its resident's job; the bedroom type and its bonus to neighbours change with it. On load, each bedroom is labelled with the crew member who lives there in your save.
- Switch ship level 0–4 (floor sizes, pillars and stairways follow the game's extension rule); your layout shifts the way the game shifts it.
- Change any facility type's level freely, or set them all to 0 / 300 / back to the game's levels.
- See boxed-in facilities (no empty tile on any side) flagged red, and a summary of knowledge output per type next to the share needed to switch into every job.
- Save and load designs.

The “Model check” in the header recomputes your real ship and compares it with the values the game itself computed (included in the export); it should report every piece as matching.

| Setting (`[Export]`) | Default | What it does |
|---|---|---|
| `ShipExportKey` | F9 | Export key |
| `ExportOnLoad` | false | Also export once after a save loads |

## 3. Danger zone: may count as cheating

These change the game's clock or the rules crew follow, or let the game play itself unattended. Leave them off for the original experience.

### Speed-up

Press **F2** to turn the speed-up on or off. While it's on, `▶▶ x5` shows in the top-right corner.

Settings, under `[Speed]`:

| Setting | Default | Meaning |
|---|---|---|
| `Multiplier` | 5 | Speed multiplier, 1–10, decimals allowed |
| `ToggleKey` | F2 | Key that toggles the speed-up |
| `ShowIndicator` | true | Show the speed label in the top-right corner |

It works the same way as Cheat Engine's speedhack: the game's clocks, including the system date and time, run faster. It isn't limited by the game's internal frame-rate catch-up, so the multiplier you set is the speed you get. Two things to know:

- It takes a few seconds to fully kick in or wear off after each toggle.
- While it's on, the in-game date and time run ahead of real time. They don't jump back when you turn it off (same as Cheat Engine), until you restart the game. Saves made in that time carry slightly-future timestamps.

### Continuous explore (连续探索)

Tap a dungeon entrance at a port and pick your parties: the empty slot at the bottom left of the 出发 (depart) page shows a **连续探索 (约 N 次)** button, where N = stamina ÷ the dungeon's cost. One click departs, and after each clear the same dungeon is entered again from the port, until stamina runs out.

![The 连续探索 (约 2 次) button at the bottom left of the depart page](docs/continuous-explore-button.webp)

- During continuous explore the clear screens are always skipped, whether or not F3 is on; prisoners and in-dungeon dialogue follow `AutoImprison` and `SkipTalk` under `[DungeonSkip]`. The party's walk-off animation when departing is skipped too. Outside continuous explore, F3 decides as before.
- Every departure goes through the game's own start code, so stamina, party choice and checks are the same as departing by hand.
- To stop: during a run, tap the dungeon entrance at the port and click **停止连续探索** at the bottom left of the 正在探险 (exploring) box, or click the "⟳ 连续探索 第N次" label at the top right. The current run finishes as normal (still skipped), and no new one starts.

  ![The 停止连续探索 button at the bottom left of the 正在探险 box](docs/continuous-explore-stop.png)

- It also stops by itself when stamina is too low, a run ends without a clear (for example a wipe), a one-time dungeon has been cleared, or `MaxRuns` is reached.
- Dungeons that cost medals don't get the button.

Settings, under `[ContinuousExplore]`:

| Setting | Default | Meaning |
|---|---|---|
| `Enabled` | true | Show the button |
| `ButtonX2` / `ButtonY2` | 0.067 / 0.921 | Button centre, as a fraction of window width / height |
| `IdleFrames` | 30 | Frames with no window open after returning before the next departure |
| `MaxRuns` | 0 | Maximum runs in a row, 0 = until stamina runs out |

### Auto job switch on full items (满仓自动转职)

Press **F5** to turn it on or off (the setting is remembered). Once a power-up item is at its inventory cap, further drops of it are thrown away. With this on, when a power-up item reaches its cap the mod runs 转职满级 on a combat-party crew, eating the capped items first:

- It waits until it's safe: no window or menu open, no exploring party in a fight, no 连续转职 running.
- Crews take turns, party by party and slot by slot. Only a crew whose current job is at max, who has a job to switch to, and for whom there's enough food to bring the new job to max is picked, so no crew is left at a low level on a new job.
- Jobs are picked by the same rules as 转职满级 (including `[JobSwitch] AllowMedalJobs`); with `[PartyChain] Mode = Balance` it follows Balance mode, see "Whole party" above.
- While feeding, items at the cap are eaten first until they're `Headroom` below it, leaving room for the next drops.
- Each switch (and a full item with no eligible crew) is listed in the F8 panel.

As with 转职满级, **switching spends the required knowledge levels**, here without you pressing anything.

| Setting (`[CapSwitch]`) | Default | What it does |
|---|---|---|
| `Enabled` | false | On or off (F5 toggles it) |
| `ToggleKey` | F5 | Key that toggles it |
| `Headroom` | 5 | Eat capped items until they're this many below the cap |
| `ShowIndicator` | true | Show a label in the top-right corner while it's on |

### Crew only do checked activities (船员只做勾选的活动)

The activities you check for a crew member (collect deck items, supply, analyze, use ship facilities) are normally only a priority: checked ones are tried first, but unchecked ones still happen. With `[CrewWork] StrictCheckboxes` on, crew **only do checked activities**:

- **One or more checked:** they choose only among the checked ones, the same way the game does (see below). Unchecked activities never happen.
- **None checked:** same as the original game; anything can happen.
- All checked is also the original game (everything is allowed).
- Leaving ship facilities unchecked stops facility visits: no usage fees, but no knowledge from facilities either.
- **Analysing means going to the 解析室 (lab).** The game's ship-facility choice can also pick the lab (when the warehouse holds items to analyse), and crew analyse there too. So crew without analyze checked never go to the lab either; only crew with analyze checked analyse.
- It reads the boxes the way the game does, so an activity setting the game applies to all crew is respected too. Only crew are affected, not merchants or visitors.
- To turn it on, set `StrictCheckboxes` to `true` under `[CrewWork]` in `BepInEx\config\hssqol.cfg`, then restart the game. There is no hotkey.

How the game chooses: in the order collect → supply → analyze → ship facility, checked ones first. With 1 checked it is forced every time; with 2 each is forced 50% of the time, with 3 each 25%. When not forced, an activity needs its own condition (a random roll or a count check). Ship facilities ignore forcing. With all or none checked nothing is forced and the order stays the same.

| Setting | Default | Meaning |
|---|---|---|
| `StrictCheckboxes` | false | Crew only do checked activities |

### Party crew skip harvest facilities (战斗队伍成员不去收获设施)

With `[PartyNoHarvest] Enabled` on, **crew in a combat party** never pick a harvest facility on their own: farm (农田), tree farm (植树厂) and ranches (牧场: chicken, pig, cow). These five are the only facilities in the game that produce a harvest. Crew outside parties harvest as usual.

- Party crew still visit every other facility and do their other activities.
- Harvesting is left to crew outside parties, so with few of them harvests come in more slowly.
- Works together with "Crew only do checked activities": party crew still choose activities by their boxes and just skip harvest facilities when choosing a facility.
- To turn it on, set `Enabled` to `true` under `[PartyNoHarvest]` in `BepInEx\config\hssqol.cfg`, then restart the game. There is no hotkey.
- Each harvest-facility pick (the first 100 per launch) is logged when `[Debug] VerboseLog` is on. A party member picking a harvest facility is shown as a warning.

| Setting | Default | Meaning |
|---|---|---|
| `Enabled` | false | Party crew skip harvest facilities |

## Other

- **Mouse wheel:** scrolls lists like the Up/Down keys (`[Input]`: `WheelScroll`, `WheelInvert`, `WheelStepsPerNotch`). Right-click keeps the game's own behaviour.
- **F1:** shows or hides the debug panel with the last power-up-to-max result. It's off at every launch (`[Debug]`).
- **`[Debug] VerboseLog`** (default off): writes the mod's diagnostic lines (feeding steps, job switches, explore runs, patch list...) to `BepInEx\LogOutput.log`. Warnings and errors are always logged. Turn it on when troubleshooting; restart the game after changing it.

## Reference docs

[`docs/`](docs/) holds reference data exported from the game's own data tables, used to understand and check the mod's calculations. The links below open the sortable, filterable pages online; a `.md` version of each sits next to it in `docs/`.

| Doc | What's in it |
|---|---|
| [Jobs](https://ruoanji.github.io/HSSQoL/docs/jobs.html) | All 49 jobs: stats by level, knowledge needed to switch, mastery bonuses, bedrooms |
| [Facilities](https://ruoanji.github.io/HSSQoL/docs/facilities.html) | All 80 facility types and how knowledge, extra effects, area effects and params are calculated |
| [Analyze](https://ruoanji.github.io/HSSQoL/docs/analyze.html) | What each analyze item turns into at each level, with real odds |
| [Loot](https://ruoanji.github.io/HSSQoL/docs/loot.html) | Enemy drops and chests for every sea area and dungeon |
| [Ports](https://ruoanji.github.io/HSSQoL/docs/ports.html) | Each port's empty lots, fixed buildings and dungeon entrances, plus dungeon stamina cost |
| [Gear & items](https://ruoanji.github.io/HSSQoL/docs/gear.html) | All 138 equipment pieces: max reforge level, max stats, reforge EXP and prices for each difficulty, plus the material EXP rules; all 125 items: power-up EXP ranges, stat gains, caps, buy and sell prices (also as `equipment.md`, `items.md`) |
| [Sea encounters and bosses](docs/encounters.md) | Which enemy table monsters that board at sea, in port and during a sea investigation come from, and when the sea-area boss appears |
| [Dungeon fights](docs/dungeon-fights.md) | How many enemy groups make up a random dungeon fight, which table they come from, enemy level in each game mode, and when a boss only appears once |
| [Free-battle opponents](https://ruoanji.github.io/HSSQoL/docs/freebattle.html) | The 142 bundled 自由对战 fleets: their tiers by Net pirate rank, every fleet's crew and monsters, how opponents are picked, and where the opponent ship appears |
| [Layout designer data](docs/layout-data.md) | The data and rules the ship layout designer uses; raw data in [`docs/data/`](docs/data/) |
| [Long-session slowdown notes](docs/perf-investigation.md) | Notes from investigating why the game slows down over long sessions (paused): measurements, what is ruled out, the open question, and how to resume |

To regenerate: press **F10** in game (`DataDump`) to write `BepInEx\hssqol-data.json`, then run `python make_loot.py`, `python make_ports.py`, `python make_jobs_html.py` or `python make_facilities_html.py` from the `docs` folder. The scripts find the game folder through the `HSS_GAME_DIR` environment variable, or take the JSON path as their first argument.

## Building

You need the .NET SDK 6 or later, and a game folder with BepInEx installed and run at least once (the build references the DLLs in `BepInEx\core` and `BepInEx\interop`).

```
dotnet build -c Release -p:GameDir="D:\SteamLibrary\steamapps\common\High Sea Saga DX"
```

The repo can live anywhere. The game folder is taken from, in order:

1. `-p:GameDir="..."` on the command line
2. the `HSS_GAME_DIR` environment variable (set it once, then just run `dotnet build -c Release`)
3. the default Steam location, `C:\Program Files (x86)\Steam\steamapps\common\High Sea Saga DX`

The build copies `HSSQoL.dll` into `BepInEx\plugins\`. If the game is running, the DLL is locked, so the copy is skipped with a warning.

## License

[MIT](LICENSE)
