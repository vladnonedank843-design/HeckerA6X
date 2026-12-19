import asyncio
def parse_version(s):
    return tuple(int(x) for x in s.split('.')[:3])
async def restart(lockdown):
    from pymobiledevice3.services.diagnostics import DiagnosticsService
    async with DiagnosticsService(lockdown=lockdown) as d:
        await d.restart()
async def wait_for_device(timeout=90):
    from pymobiledevice3.lockdown import create_using_usbmux
    for _ in range(timeout):
        try:
            await create_using_usbmux(); return True
        except Exception:
            await asyncio.sleep(1)
    return False
