# Examples

The following examples illustrate common use cases for Phonix.

## Romanian

The following files define a phonology for contemporary Romanian, and illustrates how most
of the surface alternations in Modern Romanian can be derived. Note that the example is
somewhat incomplete: the input represents an internal reconstruction of Proto-Romanian,
not Proto-Romance or Vulgar Latin, and there may be a few alternations that have slipped
by. However, the majority of the active phonological processes in Romanian should be
represented.

### `romanian.phonix`

```text
{{#include ../../examples/romanian.phonix}}
```

### Input and output

You can generate the output file with the following command line:

```text
phonix romanian.phonix -i romanian.input -o romanian.output
```

The following table shows the input and the generated output together with the output form
in Romanian orthography.

| Input | Output | Orthography |
|----|----|----|
| `vedu` | `v@'d` | văd |
| `vedi` | `ve'zj` | vezi |
| `vede` | `ve'de` | vede |
| `vedemu` | `vede'm` | vedem |
| `vedeti` | `vede'tsj` | vedeţi |
| `vedu` | `v@'d` | văd |
| `veda` | `va'd@` | vadă |
| `vezutu` | `v@zu't` | văzut |
| `venu` | `vi'n` | vin |
| `veni` | `vi'j` | vii |
| `vene` | `vi'ne` | vine |
| `venimu` | `veni'm` | venim |
| `veniti` | `veni'tsj` | veniţi |
| `venu` | `vi'n` | vin |
| `vena` | `vi'n@` | vină |
| `venitu` | `veni't` | venit |
| `esu` | `je's` | ies |
| `esi` | `je'Sj` | ieşi |
| `ese` | `je'se` | iese |
| `esimu` | `jeSi'm` | ieşim |
| `esiti` | `jeSi'tsj` | ieşiţi |
| `esu` | `je's` | ies |
| `esa` | `ja's@` | iasă |
| `esitu` | `jeSi't` | ieşit |
| `potu` | `po't` | pot |
| `poti` | `po'tsj` | poţi |
| `pote` | `` po`a'te `` | poate |
| `potemu` | `pute'm` | putem |
| `poteti` | `pute'tsj` | puteţi |
| `potu` | `po't` | pot |
| `pota` | `` po`a't@ `` | poată |
| `potutu` | `putu't` | putut |
| `keru` | `tSe'r` | cer |
| `keri` | `tSe'rj` | ceri |
| `kere` | `tSe're` | cere |
| `ke'remu` | `tSe'rem` | cerem |
| `ke'reti` | `tSe'retsj` | cereţi |
| `keru` | `tSe'r` | cer |
| `kera` | `tSa'r@` | ceară |
| `kerutu` | `tSeru't` | cerut |
| `portu` | `po'rt` | port |
| `porti` | `po'rtsj` | porţi |
| `porta` | `` po`a'rt@ `` | poartă |
| `portamu` | `purt@'m` | purtăm |
| `portati` | `purta'tsj` | purtaţi |
| `porta` | `` po`a'rt@ `` | poartă |
| `porte` | `` po`a'rte `` | poarte |
| `portatu` | `purta't` | purtat |
| `freku` | `fre'k` | frec |
| `freki` | `fre'tS` | freci |
| `freka` | `` fre`a'k@ `` | freacă |
| `frekamu` | `frek@'m` | frecăm |
| `frekati` | `freka'tsj` | frecaţi |
| `freka` | `` fre`a'k@ `` | freacă |
| `freke` | `fre'tSe` | frece |
| `klemu` | `kje'm` | chem |
| `klemi` | `kje'mj` | chemi |
| `klema` | `kja'm@` | cheamă |
| `klemamu` | `kjem@'m` | chemăm |
| `klemati` | `kjema'tsj` | chemaţi |
| `klema` | `kja'm@` | cheamă |
| `kleme` | `kja'm@` | cheamă \[Note that this is the regular outcome of the sound changes, but this form (the 3rd person subjunctive) has been analogically restored to ’cheme’ in the standard language.\] |
| `kalu` | `ka'l` | cal |
| `kali` | `ka'j` | cai |
| `udu` | `u'd` | ud |
| `uda` | `u'd@` | udă |
| `ude` | `u'de` | ude |
| `udi` | `u'zj` | uzi |
| `pro'spetu` | `` pro`a'sp@t `` | proaspăt |
| `pro'speta` | `` pro`a'sp@t@ `` | proaspătă |
| `pro'speti` | `` pro`a'spetsj `` | proaspeţi |
| `pro'spete` | `` pro`a'spete `` | proaspete |
| `osu` | `o's` | os |
| `ose` | `` o`a'se `` | oase |
| `oie` | `` o`a'je `` | oaie |
| `oi` | `oj` | oi |
| `ou` | `ow` | ou |
| `oue` | `o'w@` | ouă |
| `peske` | `pe'Ste` | peşte |
| `peski` | `pe'Stj` | peşti |
| `oklu` | `o'kj` | ochi |
| `okli` | `o'kj` | ochi |
| `klaru` | `kja'r` | chiar |
