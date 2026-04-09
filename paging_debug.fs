: KB 1024 * ;
: >KB 1024 / ;
: MB 1024 * 1024 * ;
: >MB 1024 / 1024 / ;
: GB 1024 * 1024 * 1024 * ;
: >GB 1024 / 1024 / 1024 / ;

: PML4INDEX DEC 39 >> HEX 1FF DEC & ;

: PDPTINDEX DEC 30 >> HEX 1FF DEC & ;

: PDINDEX DEC 21 >> HEX 1FF DEC & ;

: PTINDEX DEC 12 >> HEX 1FF DEC & ;

: TOINDEXES ( virt - virt )
    dup >R
    PML4INDEX
    ." PML4 INDEX: " . cr
    R> dup >R
    PDPTINDEX
    ." PDPT INDEX: " . cr
    R> dup >R
    PDINDEX
    ." PD INDEX: " . cr
    R> dup >R
    PTINDEX
    ." PT INDEX: " . cr
    R>
;

: x86CANONICAL ( addr - addr )
    dup >R
    DEC 1 47 << & IF
        R> HEX FFFF000000000000 or
    ELSE
        R> HEX 0000FFFFFFFFFFFF or
    THEN
;

( change slot to your need )
DEC 510 constvar: RECURSIVE-SLOT

: RECURSIVE@PML4 ( - addr )
   RECURSIVE-SLOT DEC 39 <<
   RECURSIVE-SLOT DEC 30 << or
   RECURSIVE-SLOT DEC 21 <<
   RECURSIVE-SLOT DEC 12 << or or
   x86CANONICAL ;

: RECURSIVE@PDPT ( pml4_i - )
   RECURSIVE-SLOT DEC 39 <<
   RECURSIVE-SLOT DEC 30 << or
   RECURSIVE-SLOT DEC 21 <<
   DEC 12 << or or
   x86CANONICAL ;

: RECURSIVE@PD ( pml4_i pdpt_i - )
  RECURSIVE-SLOT DEC 39 <<
  RECURSIVE-SLOT DEC 30 << or
  swap DEC 21 <<
  DEC 12 << or or
  x86CANONICAL ;

: RECURSIVE@PT ( pml4_i pdpt_i pd_i )
  RECURSIVE-SLOT DEC 39 <<
  rot rot DEC 30 << or
  swap DEC 21 <<
  DEC 12 << or or
  x86CANONICAL ;
