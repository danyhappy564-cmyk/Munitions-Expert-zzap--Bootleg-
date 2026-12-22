<p align="center">
  <a href="README.md"><img alt="한국어 (현재 문서)" src="https://img.shields.io/badge/%ED%95%9C%EA%B5%AD%EC%96%B4-%ED%98%84%EC%9E%AC%20%EB%AC%B8%EC%84%9C-1f6feb?style=for-the-badge"></a>
  <a href="README.en.md"><img alt="English" src="https://img.shields.io/badge/English-Read%20in%20English-6e7681?style=for-the-badge"></a>
</p>

### ⚠️ IMPORTANT NOTICE / DISCLAIMER

- **Original Author:** IcyClawz
- **Original Repository:** ClientMods
- **Original Link:** https://github.com/IcyClawz/ClientMods
- **License:** See upstream repository
- **This Port By:** R_F (danyhappy564-cmyk) — unofficial, AI-assisted port. Not affiliated with or endorsed by the original author.

1. **Reflection & Take-Downs:** I deeply reflect on the ECOT incident. As an AI-assisted "vibe coder," I will immediately delete files if the original authors ask.
2. **No Re-Distribution:** These ported builds are unverified, temporary fixes. Please do NOT re-upload or share them anywhere else.
3. **Do Not Pester Original Authors:** Never report bugs or pester original modders regarding issues from my unofficial ports.
4. **Full Credit & Respect:** I will always credit original creators on GitHub and prioritize their decisions above all else.
5. **Support Original Creators:** Instead of using my ports, please visit the original authors' Forge pages to leave kind words or tips.

---

## 변경 이력

전체 변경 이력 2개는 [`changelog/`](changelog/) 폴더에 10개씩 나눠 있습니다 (번호가 클수록 최신, 최신 파일: [`CHANGELOG-001.md`](changelog/CHANGELOG-001.md)). 릴리즈별 요약은 [Releases](../../releases).

# Munitions Expert 외 5종 (IcyClawz Client Mods)

탄약 정보를 자세히 보여 주는 **Munitions Expert**와 작은 편의 모드 다섯 개를 모은 저장소입니다. 서로 따로 동작하므로 **원하는 것만** 설치하면 됩니다.

**현재 기준 SPT 5.0**

SPT 4.1을 쓰시면 [이전 판(4.1)](https://github.com/danyhappy564-cmyk/Munitions-Expert-zzap--Bootleg-/releases/tag/4.1)을 받으십시오. 소스는 [`4.1` 브랜치](https://github.com/danyhappy564-cmyk/Munitions-Expert-zzap--Bootleg-/tree/refs/heads/4.1)에 있습니다.

원작: [IcyClawz/ClientMods](https://github.com/IcyClawz/ClientMods). 플리마켓 탄약 표시는 이 포크에서 넣은 것입니다.

## 들어 있는 모드

| 모드 | 하는 일 |
|---|---|
| **MunitionsExpert** | 탄약 정보에 관통력·장갑 피해·파편화 같은 항목을 더하고, 아이콘 바탕을 관통 등급 색으로 칠하고, 플리 매물에 `[관통력/데미지]`를 표시 |
| **ItemAttributeFix** | 줄여 쓴 값에 마우스를 올렸을 때 정확한 값을 보여 줌. MunitionsExpert와 함께 쓰기를 권함 |
| **MagazineInspector** | 탄창에 든 탄약 수를 탄창 숙련 기술에 맞춰 표시 |
| **ItemSellPrice** | 아이템 정보창에 상인이 사 주는 값을 표시 |
| **ItemContextMenuExt** | 우클릭 메뉴에서 발사 모드, 조준경 배율·영점, 전술 장치를 바로 바꿈. CustomInteractions가 필요함 |
| **CustomInteractions** | 다른 모드가 우클릭 메뉴에 항목을 더할 때 쓰는 부품. 혼자서는 하는 일이 없음 |

## 설정 (F12)

| 모드 | 항목 | 기본 | 뜻 |
|---|---|---|---|
| MunitionsExpert | 아이콘 색칠 | 켜짐 | 관통 등급 색으로 바탕을 칠함 |
| MunitionsExpert | `Unarmored`, `Class 1` ~ `Class 6+` | 보라·파랑·하늘·초록·노랑·주황·빨강 | 등급마다 쓸 색 |
| MunitionsExpert | `Show penetration/damage` | 켜짐 | 플리 매물의 `[관통력/데미지]` |
| MunitionsExpert | `Text color` | `#b6c1c7` | 그 글자의 색 |
| ItemContextMenuExt | `Scale` | 1 | 우클릭 메뉴 크기 |

## 설치

쓸 모드의 zip(`IcyClawz.<이름>-2.0.0.zip`)을 SPT 폴더에 풉니다. 모두 클라 모드이며 `BepInEx/plugins/`에 DLL 하나씩 들어갑니다.

## 빌드

```
dotnet build ClientMods.sln -c Release
```

`release/`에 모드마다 zip이 만들어집니다. 게임 설치 없이 빌드됩니다.

## 라이선스

원작과 같은 University of Illinois/NCSA Open Source License. [LICENSE](LICENSE) 참고.
