from pathlib import Path
import xml.etree.ElementTree as ET
# Team rule: don't couple Orders directly to Credits
assert not any('Credits' in r.attrib['Include']
               for r in ET.parse(Path('Orders/Orders.csproj')).iter('ProjectReference'))
