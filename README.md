<img src="https://github.com/fosterchild1/Cryptographer/blob/master/resources/icon.ico" width="64" height="64"> <img src="https://github.com/fosterchild1/Cryptographer/blob/master/resources/text.png" width="381" height="61"> 

A program that deciphers encoded strings, even if they have multiple layers of encryption. It currently supports <b>30</b> ciphers:
<br/>

<details>

<summary><b>Supported Ciphers</b></summary>

| Supported ciphers | Supported ciphers | Supported ciphers |
| --- | --- | --- |
| ASCII | Baudot | Polybius* |
| ASCII Shift | Binary | Reverse |
| Atbash | Beaufort** | ROT-47 |
| A1Z26 | Brainfuck | Scytale |
| Baconian | Caesar | Tap Code* |
| Base32 | DNA | Trilateral |
| Base45 | Hexadecimal | uuencoding |
| Base58 | Keyboard Substitution | Vigenère** |
| Base62 | Morse | XOR |
| Base64 | Octal | |
| Base85 | Playfair** | |

<b>A star</b> means that they work best using the <b>usekey</b> config, tho they do have default fallbacks.<br/>
<b>Two stars</b> means that they only work when using the <b>usekey</b> config.
</details>

# CLI Arguments
The console offers some extra arguments that the config.ini file doesn't have. Any argument written in the console will override the one in config.ini. These are:
<br/>

| Argument | Data type | Default value | What it does |
| ---  | --- | --- | --- |
| in= | string | "" | the ciphertext. doesn't need to be wrapped in quotes. <b>can also be a .txt file placed in the same folder as the .exe</b> |
| key= | string | "" | the key that will be used. doesn't need to be wrapped in quotes |
| cfg= | string | config.ini | selects the config file used. <b>the file should be in the same folder as the .exe</b> |
<br/>
Plus the ones in config.ini. (eg. <code>Cryptographer.exe --in=encrypted.txt --maxdepth=1</code>)

# Build
### prerequisites: .NET SDK 9.0
<code>git clone https://github.com/fosterchild1/Cryptographer.git</code> <code>cd Cryptographer</code> <code>dotnet build Cryptographer.sln -c Release</code>
