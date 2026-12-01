# LexiDrill


LexiDrill is a fast-paced vocabulary trainer designed to build automatic translation reflexes—making it an ideal warm-up and skill-building tool for interpreters.
Instead of passive memorization, LexiDrill trains your brain to rapidly translate single words, 3-word phrases, and common idioms under time pressure, helping both language learners and interpreters sharpen their active recall and boost interpreting speed.

<img width="600"  alt="image" src="https://github.com/user-attachments/assets/61fff449-7b24-4f65-ac2a-1af8bb5cf5d4" />


**GGUF model**: https://huggingface.co/handy-computer/parakeet-unified-en-0.6b-gguf/resolve/main/parakeet-unified-en-0.6b-Q8_0.gguf

## How to create custom datasets 
You can create your own dataset using these books:
* А. Фалалеев, А. Малофеева — «Зеленое яблоко. Устный перевод с английского языка на русский»

Just follow the xml format:
```xml
<?xml version="1.0" encoding="UTF-8"?>
<phrases>
  <pair id="1">
    <eng>green apple</eng>
    <rus>зеленое яблоко</rus>
  </pair>
...
</phrases>
```

## References:
 * https://github.com/manuc66/TranscribeCppSharp
 * https://github.com/DimQ1/SileroVad

<sub>Some icons by [Yusuke Kamiyamane](http://p.yusukekamiyamane.com/). Licensed under a [Creative Commons Attribution 3.0 License](http://creativecommons.org/licenses/by/3.0/)</sub>
