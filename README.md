# Eカード

「逆境無類カイジ」の Eカードを参考に制作した、CPU と対戦するカードゲームです。

| 項目 | 内容 |
| --- | --- |
| 制作環境 | Unity / C# |
| 制作期間 | 3日 |
| 実装テーマ | UniTask・ターン管理（既存作品を参考に制作） |
| 担当 | 個人制作（すべて本人） |

- プレイ動画：https://youtu.be/_Dlq-62YCcs
- ブラウザでプレイ：https://yozakurasun.github.io/

## ファイル構成

| ファイル | 役割 |
| --- | --- |
| `GameController.cs` | ターンの進行と勝敗判定 |
| `PlayerManager.cs` | プレイヤー側のカード管理 |
| `EnemyManager.cs` | CPU 側のカード選択 |
| `CardObject.cs` | カードの表示と操作 |
| `CardDatasInfo.cs` | カードデータ（ScriptableObject） |

## 実装したこと

- UniTask を使い、陣営選択・カード選択・勝敗判定までのターンの流れを非同期処理で管理しました。
- カードのデータを ScriptableObject で管理しました。

## 作者

保坂 雅樹（yozakurasun）
- GitHub：https://github.com/yozakurasun
- ポートフォリオ：https://2450dg0013.weebly.com/
