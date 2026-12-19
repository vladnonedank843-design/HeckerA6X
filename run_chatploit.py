import asyncio, os, sys
BASE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, BASE); sys.path.insert(0, os.path.dirname(BASE))
from pymobiledevice3.lockdown import create_using_usbmux
from chatploit.itunesstored import ChatploitItunesstored
from chatploit.common import parse_version
async def main():
    lockdown = await create_using_usbmux()
    print("[chatploit] Device:", lockdown.product_type, lockdown.product_version)
    ex = ChatploitItunesstored(log=print)
    if not ex.supports(parse_version(lockdown.product_version)):
        print("[chatploit] unsupported iOS:", lockdown.product_version); sys.exit(1)
    print("[chatploit] Running exploit...")
    await ex.run(lockdown, BASE)
    print("[chatploit] Done")
if __name__ == "__main__": asyncio.run(main())
