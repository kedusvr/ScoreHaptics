# ScoreHaptics

ノーツを切った瞬間の**中心精度の点数(0〜15)**に応じて、コントローラーの振動の強さを変える Beat Saber (PC版) の mod です。

A Beat Saber (PC) mod that changes controller haptic strength based on the center accuracy score (0–15) of each cut.

## 動作環境

- PC版 Beat Saber 1.40.8
- BSIPA 4.3系
- BeatSaberMarkupLanguage (BSML) 1.12系

## インストール

1. [Releases](../../releases) から `ScoreHaptics.dll` をダウンロードします。
2. Beat Saber の `Plugins` フォルダに入れます。

削除するときは、この DLL を消してください。

## 振動の強さ(初期設定)

| 中心点 | 強さ |
|---|---|
| 13〜15 | 40% |
| 9〜12 | 20% |
| 2〜8 | 5% |
| 0〜1 | 1% |

振動の長さは 80ms です。コントローラーによっては、弱い振動を感じないことがあります。

## 設定

曲選択画面の **Mods** タブ → **ScoreHaptics** で変更できます。

| 項目 | 内容 | 初期値 |
|---|---|---|
| Preset | 使用するプリセット(1〜5) | 1 |
| Enabled | 無効にするとゲーム本来の振動になる | On |
| High: Min Score / Strength | 上段の開始点数と強さ | 13 / 40% |
| Middle: Min Score / Strength | 中段の開始点数と強さ | 9 / 20% |
| Low: Min Score / Strength | 下段の開始点数と強さ | 2 / 5% |
| Bottom Strength | 下段の開始点数より低いときの強さ | 1% |
| Duration (ms) | 振動の長さ | 80 |

開始点数は High > Middle > Low の順に設定してください。

### プリセット

- 変更は使用中のプリセットに自動で保存されます。
- 未使用の番号に切り替えると、直前の設定のコピーから始まります。
- Enabled は全プリセット共通です。

設定は `UserData/ScoreHaptics.json`、プリセットは `UserData/ScoreHaptics.preset1.json` 〜 `preset5.json` に保存されます。

## 対象外

次の振動はゲーム本来のままです。

- ミスカット、爆弾
- チェーン
- アークの振動中に切ったノーツ

## ビルド

.NET SDK と、BSIPA・BSML を導入済みの Beat Saber が必要です。

```
dotnet build -c Release -p:BeatSaberDir="C:\path\to\Beat Saber"
```

出力先は `bin/Release/net472/ScoreHaptics.dll` です。
