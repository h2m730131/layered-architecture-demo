# layered-architecture-demo

Layer Architecture Demo 是一個計算 BMI 的 WinForms App 小程式，

把在 Form 的 Button 事件處理常式內計算 BMI 的邏輯，

經過一步一步的調整，最後完成分層 (layer) 的設計。


## 01_All-Code-in-Bmi-WinForms-App

計算 BMI 的邏輯 (**細節**) 在 Button 事件處理常式。

請注意，新增 `try catch` 時，請務必處理它，像是「寫入 log、顯示錯誤訊息 ...等」，別什麼事都不做！


## 02_Bmi-Function_程序導向設計

這裡，我們將 BMI 計算的邏輯 (business) 從 `calculateButton_Click()` 事件處理常式擷取出來成為 `CalculateBmi()` function，

從此 function 的名字，就可以一目了然知道這是在計算 BMI，讓你的程式碼 (`CalculateBmi()`) 幫你說明要做什麼。

不用像在「`calculateButton_Click()` 改變前」時，還需要瞄一下裡面的程式碼，才會知道是計算 BMI。

```csharp
calculateButton_Click() 改變前                calculateButton_Click() 改變後

double bmi = weight / (height * height);      var bmi = CalculateBmi(height, weight);
bmi = Math.Round(bmi, 2);
```

想像一下，開車時，你要發動車子，按下發動 (**界面**)，需要知道車子怎麼被發動的嗎 (**細節**)？

針對 **界面** (`CalculateBmi()`) 寫程式，而不是以 **細節** (`bmi = weight / (height * height)`) 來寫程式，

用這樣的思維寫程式，較不會把所有細節、邏輯都全寫在一個 function 內，讓一個 function 內充滿了詳細的程式碼 (**細節**)。


## 03_Bmi-Class_物件導向設計

來看看我們的 Bmi 表單，叫做 BmiForm (**Class**)，

它有 3 個 TextBox，身高的輸入、體重的輸入、與結果的輸出 (**屬性 / 狀態**)，

以及 1 個 Button，按下 Calculate 的按鈕 (**Method / 行為**)，計算後顯示在結果。

這就是一個 Bmi 表單的 **Class**。

來設計一個吧！

開始之前，想一下，什麼是 Class 呢？

簡單來說，Class 具備了「**屬性 / 狀態** 和 **Method / 行為**」。

開始吧！

我們需要一個 BMI 的計算機，叫做 Bmi (**Class**)，注意，它與表單無關，

然後需要一個計算功能，叫做 Calculate (**Method / 行為**)，它需要 2 個參數，分別為 `height` 和 `weight`，

這樣就完成另一個 `Class` 嘍。

這邊暫停一下，在敍述以上 2 個 `Class` 時，都沒談到 **細節**，都是針對 **界面** 在討論。


所以原來在 `calculateButton_Click()` 的 `CalculateBmi()` function，就改成 `new` 出一個 Bmi 的物件：

```csharp
Bmi _bmi = new Bmi();
var bmi = _bmi.Calculate(height, weight);
```

OOP 的 Class 就像是建築設計圖，Object 就是以此設計圖把房子蓋出來。


## 04_Class-Cross-Assembly

現在，我們要開始將「顯示畫面的 WinForm 表單」與「計算 BMI」各別獨立出來，

WinForm 成為了 **presentation layer**，

計算 BMI 是 **business layer**。

也因為「計算 BMI」被獨立為一個 Class Library，也就可以跨 assembly 並分享，若有其它的需要此功能，就引用此 Library，

所以再新增一個 Console App (= **presentation layer**)，換另一個畫面來呈現計算 BMI。

```
presentation layer               WinForm        Console
                                      \          /
    business layer                      計算 BMI
```


## 05_Bmi-Substitution_OOP-多型

最後，為什麼要分層呢？

如果我們需要把計算 BMI 換成「美制/英制 inches, pounds」，對，直接抽換就好，

所以我們要定義好 **presentation layer** 與 **business layer** 之間的協議，定義之間如何交握、如何傳遞資料 (**界面**)，

這邊使用 `interface` 來訂定協議，不管是哪種 BMI 計算，我們都要有一個 `Calculate` (**界面**)，

```csharp
public interface IBmi
{
    double Calculate(double height, double weight);
}
```

```
presentation layer               WinForm        Console
                                        \      /
      (之間的協議)                        IBmi
                                            |
    business layer                      計算 BMI
```

就好比，OPI 和 PPT 之間定義好了 Transaction In & Out (**界面**) 來做溝通：

```
 presentation tier                 OPI        EAP
                                     \      /
      (之間的協議)              Transaction In & Out
                                        |
     business tier                      PPT
                                        |
  data-access tier                      DB
```

可以想像一下，MES 其實也是採三層式架構 (tier)：

```
 presentation tier     business tier     data-access tier

          OPI      <->      PPT      <->     DB
```


好了，終於可以替換 "cm, kg 的 BMI" 、 "美制/英制 inches, pounds 的 BMI" 了，

留意一下，這過程中我們做了 OOP 的 Polymophism 喔！

```
presentation layer                 WinForm        Console
                                          \      /
      (之間的協議)                          IBmi
                                          /      \
    business layer           cm, kg 的 BMI        美制/英制 inches, pounds 的 BMI
```