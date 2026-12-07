using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

public class GamepadXBox : IInputActionCollection2, IInputActionCollection, IEnumerable<InputAction>, IEnumerable, IDisposable
{
	public struct XBoxActionActions
	{
		private GamepadXBox m_Wrapper;

		public InputAction JoystickLOnce => m_Wrapper.m_XBoxAction_JoystickLOnce;

		public InputAction JoystickROnce => m_Wrapper.m_XBoxAction_JoystickROnce;

		public InputAction ButtonA => m_Wrapper.m_XBoxAction_ButtonA;

		public InputAction ButtonB => m_Wrapper.m_XBoxAction_ButtonB;

		public InputAction JoystickLook => m_Wrapper.m_XBoxAction_JoystickLook;

		public InputAction ButtonMenu => m_Wrapper.m_XBoxAction_ButtonMenu;

		public InputAction ButtonX => m_Wrapper.m_XBoxAction_ButtonX;

		public InputAction ButtonY => m_Wrapper.m_XBoxAction_ButtonY;

		public InputAction ButtonLT => m_Wrapper.m_XBoxAction_ButtonLT;

		public InputAction ButtonRT => m_Wrapper.m_XBoxAction_ButtonRT;

		public InputAction ButtonLB => m_Wrapper.m_XBoxAction_ButtonLB;

		public InputAction ButtonRB => m_Wrapper.m_XBoxAction_ButtonRB;

		public bool enabled => Get().enabled;

		public XBoxActionActions(GamepadXBox wrapper)
		{
			m_Wrapper = wrapper;
		}

		public InputActionMap Get()
		{
			return m_Wrapper.m_XBoxAction;
		}

		public void Enable()
		{
			Get().Enable();
		}

		public void Disable()
		{
			Get().Disable();
		}

		public static implicit operator InputActionMap(XBoxActionActions set)
		{
			return set.Get();
		}

		public void SetCallbacks(IXBoxActionActions instance)
		{
			if (m_Wrapper.m_XBoxActionActionsCallbackInterface != null)
			{
				JoystickLOnce.started -= m_Wrapper.m_XBoxActionActionsCallbackInterface.OnJoystickLOnce;
				JoystickLOnce.performed -= m_Wrapper.m_XBoxActionActionsCallbackInterface.OnJoystickLOnce;
				JoystickLOnce.canceled -= m_Wrapper.m_XBoxActionActionsCallbackInterface.OnJoystickLOnce;
				JoystickROnce.started -= m_Wrapper.m_XBoxActionActionsCallbackInterface.OnJoystickROnce;
				JoystickROnce.performed -= m_Wrapper.m_XBoxActionActionsCallbackInterface.OnJoystickROnce;
				JoystickROnce.canceled -= m_Wrapper.m_XBoxActionActionsCallbackInterface.OnJoystickROnce;
				ButtonA.started -= m_Wrapper.m_XBoxActionActionsCallbackInterface.OnButtonA;
				ButtonA.performed -= m_Wrapper.m_XBoxActionActionsCallbackInterface.OnButtonA;
				ButtonA.canceled -= m_Wrapper.m_XBoxActionActionsCallbackInterface.OnButtonA;
				ButtonB.started -= m_Wrapper.m_XBoxActionActionsCallbackInterface.OnButtonB;
				ButtonB.performed -= m_Wrapper.m_XBoxActionActionsCallbackInterface.OnButtonB;
				ButtonB.canceled -= m_Wrapper.m_XBoxActionActionsCallbackInterface.OnButtonB;
				JoystickLook.started -= m_Wrapper.m_XBoxActionActionsCallbackInterface.OnJoystickLook;
				JoystickLook.performed -= m_Wrapper.m_XBoxActionActionsCallbackInterface.OnJoystickLook;
				JoystickLook.canceled -= m_Wrapper.m_XBoxActionActionsCallbackInterface.OnJoystickLook;
				ButtonMenu.started -= m_Wrapper.m_XBoxActionActionsCallbackInterface.OnButtonMenu;
				ButtonMenu.performed -= m_Wrapper.m_XBoxActionActionsCallbackInterface.OnButtonMenu;
				ButtonMenu.canceled -= m_Wrapper.m_XBoxActionActionsCallbackInterface.OnButtonMenu;
				ButtonX.started -= m_Wrapper.m_XBoxActionActionsCallbackInterface.OnButtonX;
				ButtonX.performed -= m_Wrapper.m_XBoxActionActionsCallbackInterface.OnButtonX;
				ButtonX.canceled -= m_Wrapper.m_XBoxActionActionsCallbackInterface.OnButtonX;
				ButtonY.started -= m_Wrapper.m_XBoxActionActionsCallbackInterface.OnButtonY;
				ButtonY.performed -= m_Wrapper.m_XBoxActionActionsCallbackInterface.OnButtonY;
				ButtonY.canceled -= m_Wrapper.m_XBoxActionActionsCallbackInterface.OnButtonY;
				ButtonLT.started -= m_Wrapper.m_XBoxActionActionsCallbackInterface.OnButtonLT;
				ButtonLT.performed -= m_Wrapper.m_XBoxActionActionsCallbackInterface.OnButtonLT;
				ButtonLT.canceled -= m_Wrapper.m_XBoxActionActionsCallbackInterface.OnButtonLT;
				ButtonRT.started -= m_Wrapper.m_XBoxActionActionsCallbackInterface.OnButtonRT;
				ButtonRT.performed -= m_Wrapper.m_XBoxActionActionsCallbackInterface.OnButtonRT;
				ButtonRT.canceled -= m_Wrapper.m_XBoxActionActionsCallbackInterface.OnButtonRT;
				ButtonLB.started -= m_Wrapper.m_XBoxActionActionsCallbackInterface.OnButtonLB;
				ButtonLB.performed -= m_Wrapper.m_XBoxActionActionsCallbackInterface.OnButtonLB;
				ButtonLB.canceled -= m_Wrapper.m_XBoxActionActionsCallbackInterface.OnButtonLB;
				ButtonRB.started -= m_Wrapper.m_XBoxActionActionsCallbackInterface.OnButtonRB;
				ButtonRB.performed -= m_Wrapper.m_XBoxActionActionsCallbackInterface.OnButtonRB;
				ButtonRB.canceled -= m_Wrapper.m_XBoxActionActionsCallbackInterface.OnButtonRB;
			}
			m_Wrapper.m_XBoxActionActionsCallbackInterface = instance;
			if (instance != null)
			{
				JoystickLOnce.started += instance.OnJoystickLOnce;
				JoystickLOnce.performed += instance.OnJoystickLOnce;
				JoystickLOnce.canceled += instance.OnJoystickLOnce;
				JoystickROnce.started += instance.OnJoystickROnce;
				JoystickROnce.performed += instance.OnJoystickROnce;
				JoystickROnce.canceled += instance.OnJoystickROnce;
				ButtonA.started += instance.OnButtonA;
				ButtonA.performed += instance.OnButtonA;
				ButtonA.canceled += instance.OnButtonA;
				ButtonB.started += instance.OnButtonB;
				ButtonB.performed += instance.OnButtonB;
				ButtonB.canceled += instance.OnButtonB;
				JoystickLook.started += instance.OnJoystickLook;
				JoystickLook.performed += instance.OnJoystickLook;
				JoystickLook.canceled += instance.OnJoystickLook;
				ButtonMenu.started += instance.OnButtonMenu;
				ButtonMenu.performed += instance.OnButtonMenu;
				ButtonMenu.canceled += instance.OnButtonMenu;
				ButtonX.started += instance.OnButtonX;
				ButtonX.performed += instance.OnButtonX;
				ButtonX.canceled += instance.OnButtonX;
				ButtonY.started += instance.OnButtonY;
				ButtonY.performed += instance.OnButtonY;
				ButtonY.canceled += instance.OnButtonY;
				ButtonLT.started += instance.OnButtonLT;
				ButtonLT.performed += instance.OnButtonLT;
				ButtonLT.canceled += instance.OnButtonLT;
				ButtonRT.started += instance.OnButtonRT;
				ButtonRT.performed += instance.OnButtonRT;
				ButtonRT.canceled += instance.OnButtonRT;
				ButtonLB.started += instance.OnButtonLB;
				ButtonLB.performed += instance.OnButtonLB;
				ButtonLB.canceled += instance.OnButtonLB;
				ButtonRB.started += instance.OnButtonRB;
				ButtonRB.performed += instance.OnButtonRB;
				ButtonRB.canceled += instance.OnButtonRB;
			}
		}
	}

	public interface IXBoxActionActions
	{
		void OnJoystickLOnce(InputAction.CallbackContext context);

		void OnJoystickROnce(InputAction.CallbackContext context);

		void OnButtonA(InputAction.CallbackContext context);

		void OnButtonB(InputAction.CallbackContext context);

		void OnJoystickLook(InputAction.CallbackContext context);

		void OnButtonMenu(InputAction.CallbackContext context);

		void OnButtonX(InputAction.CallbackContext context);

		void OnButtonY(InputAction.CallbackContext context);

		void OnButtonLT(InputAction.CallbackContext context);

		void OnButtonRT(InputAction.CallbackContext context);

		void OnButtonLB(InputAction.CallbackContext context);

		void OnButtonRB(InputAction.CallbackContext context);
	}

	private readonly InputActionMap m_XBoxAction;

	private IXBoxActionActions m_XBoxActionActionsCallbackInterface;

	private readonly InputAction m_XBoxAction_JoystickLOnce;

	private readonly InputAction m_XBoxAction_JoystickROnce;

	private readonly InputAction m_XBoxAction_ButtonA;

	private readonly InputAction m_XBoxAction_ButtonB;

	private readonly InputAction m_XBoxAction_JoystickLook;

	private readonly InputAction m_XBoxAction_ButtonMenu;

	private readonly InputAction m_XBoxAction_ButtonX;

	private readonly InputAction m_XBoxAction_ButtonY;

	private readonly InputAction m_XBoxAction_ButtonLT;

	private readonly InputAction m_XBoxAction_ButtonRT;

	private readonly InputAction m_XBoxAction_ButtonLB;

	private readonly InputAction m_XBoxAction_ButtonRB;

	public InputActionAsset asset { get; }

	public InputBinding? bindingMask
	{
		get
		{
			return asset.bindingMask;
		}
		set
		{
			asset.bindingMask = value;
		}
	}

	public ReadOnlyArray<InputDevice>? devices
	{
		get
		{
			return asset.devices;
		}
		set
		{
			asset.devices = value;
		}
	}

	public ReadOnlyArray<InputControlScheme> controlSchemes => asset.controlSchemes;

	public IEnumerable<InputBinding> bindings => asset.bindings;

	public XBoxActionActions XBoxAction => new XBoxActionActions(this);

	public GamepadXBox()
	{
		asset = InputActionAsset.FromJson("{\n    \"name\": \"GamepadXBox\",\n    \"maps\": [\n        {\n            \"name\": \"XBox Action\",\n            \"id\": \"394e0da5-8743-49c9-8315-85dcef96cc9a\",\n            \"actions\": [\n                {\n                    \"name\": \"JoystickL Once\",\n                    \"type\": \"Button\",\n                    \"id\": \"083e4b85-fc8c-4402-9083-08ce420eba20\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"JoystickR Once\",\n                    \"type\": \"Button\",\n                    \"id\": \"2d469952-845b-493f-a654-e3a6342264fb\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"ButtonA\",\n                    \"type\": \"Button\",\n                    \"id\": \"de3ed5b7-3a6f-4db3-b6f1-6395e2e51aa2\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"ButtonB\",\n                    \"type\": \"Button\",\n                    \"id\": \"d3a100ee-eccc-4f06-9ef0-df35302c2b7f\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"Joystick Look\",\n                    \"type\": \"PassThrough\",\n                    \"id\": \"3338c85f-6cad-48d0-a91d-6f9f3823c709\",\n                    \"expectedControlType\": \"\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"ButtonMenu\",\n                    \"type\": \"Button\",\n                    \"id\": \"ff6278f7-6660-4eca-b84c-9a46a71a8f36\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"ButtonX\",\n                    \"type\": \"Button\",\n                    \"id\": \"618444da-40f9-4590-ab71-dd962273be94\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"ButtonY\",\n                    \"type\": \"Button\",\n                    \"id\": \"68b7a350-6999-460e-a0da-0f9dad4eea4b\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"ButtonLT\",\n                    \"type\": \"Button\",\n                    \"id\": \"b8fe2d42-1749-4e5f-a233-b74665781163\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"ButtonRT\",\n                    \"type\": \"Button\",\n                    \"id\": \"aed1e3aa-51d2-4009-b49f-07a5f1e261ac\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"ButtonLB\",\n                    \"type\": \"Button\",\n                    \"id\": \"4a70a83b-21ec-4b54-aad6-6539c0cff58e\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"ButtonRB\",\n                    \"type\": \"Button\",\n                    \"id\": \"96d591fc-533e-44cb-9755-0e3e6bef7cfe\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                }\n            ],\n            \"bindings\": [\n                {\n                    \"name\": \"\",\n                    \"id\": \"ca769569-2331-4003-bb36-955471d770b6\",\n                    \"path\": \"<Gamepad>/leftStick/left\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"JoystickL Once\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"34665fa7-dab5-4556-86aa-49ce47ba2ac3\",\n                    \"path\": \"<Gamepad>/leftStick/up\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"JoystickL Once\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"72fc5067-f16a-4c08-919e-6656e38aa376\",\n                    \"path\": \"<Gamepad>/dpad/left\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"JoystickL Once\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"c6bf7d09-3631-43b6-9b4f-7b4199ca4662\",\n                    \"path\": \"<Gamepad>/dpad/up\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"JoystickL Once\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"6e39690b-5705-4e7e-9e34-bc51822cdc7a\",\n                    \"path\": \"<Gamepad>/rightStick/left\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"JoystickL Once\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"5994ed09-1208-420c-a467-6cad47fc4056\",\n                    \"path\": \"<Gamepad>/rightStick/up\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"JoystickL Once\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"50fc20bb-5beb-4d6f-8c4e-0b6debcc27df\",\n                    \"path\": \"<Gamepad>/leftStick/right\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"JoystickR Once\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"642204b1-6042-4c56-90ee-56b6875798f2\",\n                    \"path\": \"<Gamepad>/leftStick/down\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"JoystickR Once\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"ebdb886a-5503-45b5-94b0-24e888040bed\",\n                    \"path\": \"<Gamepad>/dpad/right\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"JoystickR Once\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"a124c438-7fe5-4885-899b-ae60e40163dd\",\n                    \"path\": \"<Gamepad>/dpad/down\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"JoystickR Once\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"f681d6e5-da09-4d4b-86ba-7a8e365cd4cf\",\n                    \"path\": \"<Gamepad>/rightStick/right\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"JoystickR Once\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"2a769708-af58-408f-8788-64ab352dc723\",\n                    \"path\": \"<Gamepad>/rightStick/down\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"JoystickR Once\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"a3ec246a-2b8d-4aa1-a182-4f34ff8aea36\",\n                    \"path\": \"<Gamepad>/buttonSouth\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"ButtonA\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"cd23762e-5048-49ed-8b02-216055023d4c\",\n                    \"path\": \"<Gamepad>/buttonEast\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"ButtonB\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"0a1f71f2-6f68-4d94-9a2f-ae95cc635c8d\",\n                    \"path\": \"<Gamepad>/rightStick\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"Joystick Look\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"64045183-821f-4192-bd7f-9fa761f5db00\",\n                    \"path\": \"<Gamepad>/start\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"ButtonMenu\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"9d04c091-49d4-447e-9922-3be67f1414be\",\n                    \"path\": \"<Gamepad>/buttonWest\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"ButtonX\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"28baab42-7f5b-487e-a4c3-076abe69843e\",\n                    \"path\": \"<Gamepad>/rightTrigger\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"ButtonRT\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"9e60bb86-b546-44bc-a461-ea0801269203\",\n                    \"path\": \"<Gamepad>/buttonSouth\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"ButtonRT\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"803a8b70-1c94-4b96-97ab-c503a1d482d0\",\n                    \"path\": \"<Gamepad>/leftTrigger\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"ButtonLT\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"97ef1da6-775c-4909-a958-afaceb935a60\",\n                    \"path\": \"<Gamepad>/leftShoulder\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"ButtonLB\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"99eab7a5-06c9-4740-9fae-67789f583735\",\n                    \"path\": \"<Gamepad>/rightShoulder\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"ButtonRB\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"a2d23a46-f5a8-49db-a8b3-b9a68c10cb64\",\n                    \"path\": \"<XInputController>/buttonNorth\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"ButtonY\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                }\n            ]\n        }\n    ],\n    \"controlSchemes\": []\n}");
		m_XBoxAction = asset.FindActionMap("XBox Action", throwIfNotFound: true);
		m_XBoxAction_JoystickLOnce = m_XBoxAction.FindAction("JoystickL Once", throwIfNotFound: true);
		m_XBoxAction_JoystickROnce = m_XBoxAction.FindAction("JoystickR Once", throwIfNotFound: true);
		m_XBoxAction_ButtonA = m_XBoxAction.FindAction("ButtonA", throwIfNotFound: true);
		m_XBoxAction_ButtonB = m_XBoxAction.FindAction("ButtonB", throwIfNotFound: true);
		m_XBoxAction_JoystickLook = m_XBoxAction.FindAction("Joystick Look", throwIfNotFound: true);
		m_XBoxAction_ButtonMenu = m_XBoxAction.FindAction("ButtonMenu", throwIfNotFound: true);
		m_XBoxAction_ButtonX = m_XBoxAction.FindAction("ButtonX", throwIfNotFound: true);
		m_XBoxAction_ButtonY = m_XBoxAction.FindAction("ButtonY", throwIfNotFound: true);
		m_XBoxAction_ButtonLT = m_XBoxAction.FindAction("ButtonLT", throwIfNotFound: true);
		m_XBoxAction_ButtonRT = m_XBoxAction.FindAction("ButtonRT", throwIfNotFound: true);
		m_XBoxAction_ButtonLB = m_XBoxAction.FindAction("ButtonLB", throwIfNotFound: true);
		m_XBoxAction_ButtonRB = m_XBoxAction.FindAction("ButtonRB", throwIfNotFound: true);
	}

	public void Dispose()
	{
		UnityEngine.Object.Destroy(asset);
	}

	public bool Contains(InputAction action)
	{
		return asset.Contains(action);
	}

	public IEnumerator<InputAction> GetEnumerator()
	{
		return asset.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void Enable()
	{
		asset.Enable();
	}

	public void Disable()
	{
		asset.Disable();
	}

	public InputAction FindAction(string actionNameOrId, bool throwIfNotFound = false)
	{
		return asset.FindAction(actionNameOrId, throwIfNotFound);
	}

	public int FindBinding(InputBinding bindingMask, out InputAction action)
	{
		return asset.FindBinding(bindingMask, out action);
	}
}
